using System;
using System.IO;
using System.Linq;
using System.Text;
using libsignal;
using libsignal.ecc;
using libsignal.protocol;
using libsignal.state;

namespace nourish
{
    internal static class Extensions
    {
        public static CiphertextMessage Encrypt(this SessionCipher cipher, byte[] data)
        {
            return cipher.encrypt(data);
        }

        public static CiphertextMessage Encrypt(this SessionCipher cipher, string data)
        {
            return cipher.encrypt(Encoding.UTF8.GetBytes(data));
        }

        public static InitialData DeerializeInitialData(this byte[] initDataBytes)
        {
            using Stream inpStr = new MemoryStream(initDataBytes);
            using var br = new BinaryReader(inpStr);

            var addressNameBytesLen = br.ReadUInt32();
            var addressNameBytes = new byte[addressNameBytesLen];
            if (br.BaseStream.Read(addressNameBytes, 0, (int) addressNameBytesLen) != addressNameBytesLen)
                throw new Exception("failed to read address name from initial data");

            var addressName = Encoding.UTF8.GetString(addressNameBytes);
            var deviceId = br.ReadUInt32();

            var preKeyBundleBytesLen = br.ReadUInt32();
            var preKeyBundleBytes = new byte[preKeyBundleBytesLen];
            if (br.BaseStream.Read(preKeyBundleBytes, 0, (int) preKeyBundleBytesLen) != preKeyBundleBytesLen)
                throw new Exception("failed to read pre key bundle from initial data");

            var preKeyBundle = preKeyBundleBytes.DeserializePreKeyBundle();

            var initialData = new InitialData
            {
                Address = new SignalProtocolAddress(addressName, deviceId),
                PreKeyBundle = preKeyBundle
            };
            return initialData;
        }

        public static byte[] SerializeInitialData(this InitialData initData)
        {
            using var ms = new MemoryStream();
            using var writer = new BinaryWriter(ms);

            var addressNameBytes = Encoding.UTF8.GetBytes(initData.Address.Name);
            writer.Write((uint) addressNameBytes.Length);
            writer.Write(addressNameBytes);
            writer.Write(initData.Address.DeviceId);

            var preKeyBundleBytes = initData.PreKeyBundle.SerializePreKeyBundle();
            writer.Write((uint) preKeyBundleBytes.Length);
            writer.Write(preKeyBundleBytes);

            writer.Close();
            return ms.GetBuffer();
        }

        public static byte[] SerializePreKeyBundle(this PreKeyBundle bundle)
        {
            using var ms = new MemoryStream();
            using var writer = new BinaryWriter(ms);

            writer.Write(bundle.getRegistrationId());
            writer.Write(bundle.getDeviceId());
            writer.Write(bundle.getPreKeyId());
            var preKeyBytes = bundle.getPreKey().serialize().Skip(1).ToArray();
            writer.Write((uint) preKeyBytes.Length);
            writer.Write(preKeyBytes);
            writer.Write(bundle.getSignedPreKeyId());
            var signedPreKeyBytes = bundle.getSignedPreKey().serialize().Skip(1).ToArray();
            writer.Write((uint) signedPreKeyBytes.Length);
            writer.Write(signedPreKeyBytes);
            var signedPreKeySignatureBytes = bundle.getSignedPreKeySignature();
            writer.Write((uint) signedPreKeySignatureBytes.Length);
            writer.Write(signedPreKeySignatureBytes);
            var identityKeyBytes = bundle.getIdentityKey().serialize();
            writer.Write((uint) identityKeyBytes.Length);
            writer.Write(identityKeyBytes);

            writer.Close();
            return ms.GetBuffer();
        }

        public static PreKeyBundle DeserializePreKeyBundle(this byte[] bundleBytes)
        {
            PreKeyBundle pkb = null;
            using Stream inpStr = new MemoryStream(bundleBytes);
            using var br = new BinaryReader(inpStr);
            var registrationId = br.ReadUInt32();
            var deviceId = br.ReadUInt32();

            var preKeyId = br.ReadUInt32();
            var preKeyLen = br.ReadUInt32();
            var preKeyBytes = new byte[preKeyLen];
            if (br.BaseStream.Read(preKeyBytes, 0, (int) preKeyLen) != preKeyLen)
                throw new Exception("failed to read prekey from serialized prekeybundle");

            var preKeyPublic = new DjbECPublicKey(preKeyBytes);

            var signedPreKeyId = br.ReadUInt32();
            var signedPreKeyLen = br.ReadUInt32();
            var signedPreKeyBytes = new byte[signedPreKeyLen];
            if (br.BaseStream.Read(signedPreKeyBytes, 0, (int) signedPreKeyLen) != signedPreKeyLen)
                throw new Exception("failed to read signed prekey from serialized prekeybundle");

            var signedPreKeyPublic = new DjbECPublicKey(signedPreKeyBytes);

            var signedPreKeySignatureLen = br.ReadUInt32();
            var signedPreKeySignatureBytes = new byte[signedPreKeySignatureLen];
            if (br.BaseStream.Read(signedPreKeySignatureBytes, 0, (int) signedPreKeySignatureLen) !=
                signedPreKeySignatureLen)
                throw new Exception("failed to read signed prekey signature from serialized prekeybundle");

            var identityKeyLen = br.ReadUInt32();
            var identityKeyBytes = new byte[identityKeyLen];
            if (br.BaseStream.Read(identityKeyBytes, 0, (int) identityKeyLen) != identityKeyLen)
                throw new Exception("failed to read identity key from serialized prekeybundle");

            var identityKey = new IdentityKey(identityKeyBytes, 0);

            pkb = new PreKeyBundle(registrationId, deviceId, preKeyId, preKeyPublic, signedPreKeyId,
                signedPreKeyPublic, signedPreKeySignatureBytes, identityKey);
            return pkb;
        }
    }
}