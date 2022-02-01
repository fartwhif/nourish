using libsignal;
using libsignal.state;

namespace nourish
{
    internal class InitialData
    {
        public SignalProtocolAddress Address { get; set; }
        public PreKeyBundle PreKeyBundle { get; set; }
    }
}