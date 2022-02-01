using System;
using System.Collections.Generic;
using libsignal;
using libsignal.state;
using libsignal.state.impl;
using libsignal.util;

namespace nourish
{
    internal class SignalWrapper
    {
        private const bool ExtendedRange = true;

        public SignalWrapper(string name, uint deviceId)
        {
            Address = new SignalProtocolAddress(name, deviceId);
        }

        private IdentityKeyPair IdentityKeyPair { get; set; }
        private uint RegistrationId { get; set; }
        private IList<PreKeyRecord> PreKeys { get; set; }
        private int PreKeyId { get; set; }

        private SignedPreKeyRecord SignedPreKey { get; set; }
        private uint SignedPreKeyId { get; set; }
        public SignalProtocolAddress Address { get; }
        private uint StartId { get; set; }

        private SignalProtocolStore Store { get; set; }

        public uint DeviceId => Address.DeviceId;

        public PreKeyBundle GetPreKeyBundle()
        {
            var g = new PreKeyBundle(
                RegistrationId, Address.DeviceId,
                PreKeys[PreKeyId].getId(),
                PreKeys[PreKeyId].getKeyPair().getPublicKey(),
                SignedPreKey.getId(),
                SignedPreKey.getKeyPair().getPublicKey(),
                SignedPreKey.getSignature(),
                IdentityKeyPair.getPublicKey());
            PreKeyId++;
            return g;
        }

        public void Install()
        {
            var rand = new Random();
            var byaUint = new byte[4];
            rand.NextBytes(byaUint);
            StartId = BitConverter.ToUInt32(byaUint);
            rand.NextBytes(byaUint);
            IdentityKeyPair = KeyHelper.generateIdentityKeyPair();
            RegistrationId = KeyHelper.generateRegistrationId(ExtendedRange);
            PreKeys = KeyHelper.generatePreKeys(StartId, 100);
            SignedPreKey = KeyHelper.generateSignedPreKey(IdentityKeyPair, 0);
            Store = new InMemorySignalProtocolStore(IdentityKeyPair, RegistrationId);
            Store.StorePreKey(PreKeys[PreKeyId].getId(), PreKeys[PreKeyId]);
            Store.StoreSignedPreKey(SignedPreKey.getId(), SignedPreKey);
            // Store identityKeyPair somewhere durable and safe.
            // Store registrationId somewhere durable and safe.

            // Store preKeys in PreKeyStore.
            // Store signed prekey in SignedPreKeyStore.
        }

        public SessionBuilder NewSessionBuilder(SignalProtocolAddress remoteAddress)
        {
            return new(Store, remoteAddress);
        }

        public SessionCipher NewSessionCipher(SignalProtocolAddress remoteAddress)
        {
            return new(Store, remoteAddress);
        }

        public SessionCipher BuildSession(PreKeyBundle retrievedPreKey, SignalProtocolAddress remoteAddress)
        {
// Instantiate a SessionBuilder for a remote recipientId + deviceId tuple.
            var sessionBuilder = new SessionBuilder(Store, remoteAddress);

// Build a session with a PreKey retrieved from the server.
            sessionBuilder.process(retrievedPreKey);
            return new SessionCipher(Store, remoteAddress);
        }
    }
}