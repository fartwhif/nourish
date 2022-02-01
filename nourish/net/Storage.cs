// using System;
// using System.Collections.Generic;
// using libsignal;
// using libsignal.state;
//
// namespace nourish
// {
//     public class MyIdentityKeyStore : IdentityKeyStore
//     {
//         public IdentityKeyPair GetIdentityKeyPair()
//         {
//             throw new NotImplementedException();
//         }
//
//         public uint GetLocalRegistrationId()
//         {
//             throw new NotImplementedException();
//         }
//
//         public bool SaveIdentity(SignalProtocolAddress address, IdentityKey identityKey)
//         {
//             throw new NotImplementedException();
//         }
//
//         public bool IsTrustedIdentity(SignalProtocolAddress address, IdentityKey identityKey, Direction direction)
//         {
//             throw new NotImplementedException();
//         }
//
//         public IdentityKey GetIdentity(SignalProtocolAddress address)
//         {
//             throw new NotImplementedException();
//         }
//     }
//
//     public class MyPreKeyStore : PreKeyStore
//     {
//         public PreKeyRecord LoadPreKey(uint preKeyId)
//         {
//             throw new NotImplementedException();
//         }
//
//         public void StorePreKey(uint preKeyId, PreKeyRecord record)
//         {
//             throw new NotImplementedException();
//         }
//
//         public bool ContainsPreKey(uint preKeyId)
//         {
//             throw new NotImplementedException();
//         }
//
//         public void RemovePreKey(uint preKeyId)
//         {
//             throw new NotImplementedException();
//         }
//     }
//
//     public class MySignedPreKeyStore : SignedPreKeyStore
//     {
//         public SignedPreKeyRecord LoadSignedPreKey(uint signedPreKeyId)
//         {
//             throw new NotImplementedException();
//         }
//
//         public List<SignedPreKeyRecord> LoadSignedPreKeys()
//         {
//             throw new NotImplementedException();
//         }
//
//         public void StoreSignedPreKey(uint signedPreKeyId, SignedPreKeyRecord record)
//         {
//             throw new NotImplementedException();
//         }
//
//         public bool ContainsSignedPreKey(uint signedPreKeyId)
//         {
//             throw new NotImplementedException();
//         }
//
//         public void RemoveSignedPreKey(uint signedPreKeyId)
//         {
//             throw new NotImplementedException();
//         }
//     }
//
//     public class MySessionStore : SessionStore
//     {
//         public SessionRecord LoadSession(SignalProtocolAddress address)
//         {
//             throw new NotImplementedException();
//         }
//
//         public List<uint> GetSubDeviceSessions(string name)
//         {
//             throw new NotImplementedException();
//         }
//
//         public void StoreSession(SignalProtocolAddress address, SessionRecord record)
//         {
//             throw new NotImplementedException();
//         }
//
//         public bool ContainsSession(SignalProtocolAddress address)
//         {
//             throw new NotImplementedException();
//         }
//
//         public void DeleteSession(SignalProtocolAddress address)
//         {
//             throw new NotImplementedException();
//         }
//
//         public void DeleteAllSessions(string name)
//         {
//             throw new NotImplementedException();
//         }
//     }
// }

