using libsignal;
using Lidgren.Network;

namespace nourish
{
    internal class ActualPeer
    {
        public InitialData InitialData { get; set; }
        public SessionCipher Cipher { get; set; }
        public NetConnection Connection { get; set; }
    }
}