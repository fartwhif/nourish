using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using libsignal.protocol;
using libsignal.state;
using Lidgren.Network;

#pragma warning disable 168

namespace nourish
{
    public class Communication
    {
        public Communication(string myName)
        {
            Signal = new SignalWrapper(myName, 0);
            Signal.Install();
        }

        private SignalWrapper Signal { get; }
        private NetServer Server { get; set; }
        private NetClient Client { get; set; }

        private List<ActualPeer> Sessions { get; } = new();

        public void Listen()
        {
            if (Server != null) return;
            var config = new NetPeerConfiguration("application name") {Port = 12345};
            Server = new NetServer(config);
            Server.Start();
        }

        public void PollInbound()
        {
            if (Client != null) PollInbound2(Client);

            if (Server != null) PollInbound2(Server);
        }

        internal event OnDataInboundDelegate OnDataInbound;

        private void PollInbound2(NetPeer peer)
        {
            NetIncomingMessage message;
            while ((message = peer.ReadMessage()) != null)
            {
                var existing = GetExistingActualPeer(message.SenderConnection);
                switch (message.MessageType)
                {
                    case NetIncomingMessageType.Data:
                        var data = message.ReadBytes(message.LengthBytes);
                        Console.WriteLine($"Got {message.LengthBytes}:{data.Length} bytes");
                        if (existing == null)
                            StartInboundSession(message.SenderConnection, data);
                        else
                            try
                            {
                                var plainText = Decrypt(existing, data);
                                if (plainText != null)
                                    OnDataInbound?.Invoke(existing, plainText);
                                else
                                    Console.WriteLine("failed to decrypt data");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.ToString());
                            }

                        break;
                    case NetIncomingMessageType.StatusChanged:
                        // handle connection status messages
                        Console.WriteLine(
                            $"{message.SenderConnection.RemoteEndPoint} {message.SenderConnection.Status}");
                        switch (message.SenderConnection.Status)
                        {
                            case NetConnectionStatus.Connected:
                                if (existing == null)
                                {
                                    Console.WriteLine("Sending Initial Data");
                                    SendInitialData(message.SenderConnection);
                                }

                                break;
                        }

                        break;

                    case NetIncomingMessageType.DebugMessage:
                        // handle debug messages
                        // (only received when compiled in DEBUG mode)
                        Console.WriteLine(message.ReadString());
                        break;
                    default:
                        Console.WriteLine("unhandled message with type: " + message.MessageType);
                        Console.WriteLine(message.ReadString());
                        break;
                }
            }
        }

        public void Send(string what)
        {
            for (var i = 0; i < Sessions.Count; i++)
            {
                var session = Sessions[i];

                if (session.Cipher.getRemoteRegistrationId() == Signal.DeviceId)
                    //loopback
                    //disable this scenario during connection phase
                    continue;

                var cipherText = session.Cipher.Encrypt(what);
                var messageType = (CiphertextMessageTypes) cipherText.getType();
                var cipherTextBytes = cipherText.serialize();
                var msg = session.Connection.Peer.CreateMessage();
                msg.Data = cipherTextBytes;
                msg.LengthBytes = cipherTextBytes.Length;
                Console.WriteLine($"Sending {messageType} message of {cipherTextBytes.Length} bytes");
                var result = session.Connection.SendMessage(msg, NetDeliveryMethod.ReliableOrdered, 0);
            }
        }


        private byte[] Decrypt(ActualPeer existing, byte[] data)
        {
            //this is a nasty hack, figure out how to use ad-hoc properly
            try
            {
                var sm = new SignalMessage(data);
                return existing.Cipher.decrypt(sm);
            }
            catch (Exception ex)
            {
                try
                {
                    var pksm = new PreKeySignalMessage(data);
                    return existing.Cipher.decrypt(pksm);
                }
                catch (Exception ex2)
                {
                }
            }

            return null;
        }


        public void Connect(string ipAddress)
        {
            var config = new NetPeerConfiguration("application name");
            Client = new NetClient(config);
            Client.Start();
            Client.Connect(ipAddress, 12345);
            //Connect(Client);
        }

        private void SendInitialData(NetConnection peer)
        {
            var init = new InitialData
            {
                Address = Signal.Address,
                PreKeyBundle = Signal.GetPreKeyBundle()
            };
            var initBytes = init.SerializeInitialData();

            var msg = peer.Peer.CreateMessage();
            msg.Data = initBytes;
            msg.LengthBytes = initBytes.Length;

            var result = peer.Peer.SendMessage(msg, peer, NetDeliveryMethod.ReliableOrdered);
            Console.WriteLine($"Initial data: {result}");
        }

        private ActualPeer GetExistingActualPeer(NetConnection remote)
        {
            if (remote?.RemoteEndPoint == null) return null;

            var existing =
                Sessions
                    .Where(k => k.Connection != null)
                    .DefaultIfEmpty()
                    .FirstOrDefault(k =>
                        k != null &&
                        k.Connection.RemoteUniqueIdentifier.Equals(remote.RemoteUniqueIdentifier));
            return existing;
        }

        private bool StartInboundSession(NetConnection remote, byte[] initialBytes)
        {
            try
            {
                if (initialBytes.Length == 0) throw new Exception("inbound message is empty");

                var initData = initialBytes.DeerializeInitialData();
                var existing =
                    Sessions
                        .FirstOrDefault(k =>
                            k.Connection.RemoteUniqueIdentifier.Equals(remote.RemoteUniqueIdentifier) &&
                            k.InitialData.Address.Equals(initData.Address));
                if (existing != null) throw new Exception("peer already has a session");

                if (initData.Address.DeviceId == Signal.DeviceId)
                {
                    remote.Disconnect("loopback connections are disabled");
                    throw new Exception("loopback connections are disabled");
                }

                var cipher = Signal.BuildSession(initData.PreKeyBundle, initData.Address);
                Sessions.Add(new ActualPeer
                {
                    Cipher = cipher,
                    Connection = remote,
                    InitialData = initData
                });
                Console.WriteLine(
                    $"Session started with {Sessions[^1].Connection.RemoteEndPoint}:{Sessions[^1].InitialData.Address.Name}");
                Console.WriteLine($"{Sessions.Count} session{(Sessions.Count == 1 ? "" : "s")} total");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static void TestCrypto()
        {
            var a = new SignalWrapper("a", 0);
            var b = new SignalWrapper("b", 0);
            a.Install();
            b.Install();
            var bundleA = a.GetPreKeyBundle();
            var bundleB = b.GetPreKeyBundle();


            // var sessionA = a.BuildSession(bundleB, b.Address);
            // var sessionB = b.BuildSession(bundleA, a.Address);

            //var sessionA = a.BuildSession(null, b.Address);
            //var sessionB = b.BuildSession(null, a.Address);

            var builderA = a.NewSessionBuilder(b.Address);
            var builderB = b.NewSessionBuilder(a.Address);


            //builderA.process(b.GetPreKeyBundle());
            //builderB.process(a.GetPreKeyBundle());

            builderA.process(a.GetPreKeyBundle());

            var cipherA = a.NewSessionCipher(b.Address);
            var cipherB = b.NewSessionCipher(a.Address);

            // var promise = sessionBuilder.processPreKey({
            //     registrationId: <Number>,
            //     identityKey: <ArrayBuffer>,
            //     signedPreKey: {
            //         keyId     : <Number>,
            //         publicKey : <ArrayBuffer>,
            //         signature : <ArrayBuffer>
            //     },
            //     preKey: {
            //         keyId     : <Number>,
            //         publicKey : <ArrayBuffer>
            //     }
            // });

            for (var i = 0; i < int.MaxValue - 1; i++)
            {
                var encryptedFromA = cipherA.Encrypt("hello from a");
                var encryptedFromAType = (CiphertextMessageTypes) encryptedFromA.getType();
                var encFromAser = encryptedFromA.serialize();
                var smsgFromA = new PreKeySignalMessage(encFromAser);
                var msgVer = (CiphertextMessageTypes) smsgFromA.getMessageVersion();

                var bobPreKey = new PreKeyBundle(smsgFromA.getRegistrationId(), 0,
                    smsgFromA.PreKeyId, smsgFromA.getBaseKey(),
                    smsgFromA.getSignedPreKeyId(), null, null, smsgFromA.getIdentityKey());
                //builderB.process(new PreKeyBundle(smsgFromA.getRegistrationId()));

                builderB.process(bobPreKey);

                var decryptedFromA = cipherB.decrypt(smsgFromA);
                var msgFromA = Encoding.UTF8.GetString(decryptedFromA);

                var encryptedFromB = cipherB.Encrypt("hello from b");
                var encFromBser = encryptedFromB.serialize();
                //since session B decrypted A's PreKeySignalMessage B now has a session established and will generate plain SignalMessages when it encrypts for a
                var smsgFromB_2 = new SignalMessage(encFromBser);
                //var smsgFromB = new PreKeySignalMessage(encFromBser);
                var decryptedFromB = cipherA.decrypt(smsgFromB_2);
                var msgFromB = Encoding.UTF8.GetString(decryptedFromB);

                Console.WriteLine(msgFromA);
                Console.WriteLine(msgFromB);
                Console.WriteLine(i);
            }
        }

        internal delegate void OnDataInboundDelegate(ActualPeer peer, byte[] data);

        private enum CiphertextMessageTypes : uint
        {
            PreKey = CiphertextMessage.PREKEY_TYPE,
            Whisper = CiphertextMessage.WHISPER_TYPE,
            SenderKey = CiphertextMessage.SENDERKEY_TYPE,
            PreKeyDistribution = CiphertextMessage.SENDERKEY_DISTRIBUTION_TYPE
        }
    }
}