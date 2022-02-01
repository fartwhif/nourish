using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace nourish.tris
{
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public class GameSave : ISerializable
    {
        public string Signature = "";
        public Stats Stats;
        public Tetris Tetris;
        public string Version = "";

        public GameSave()
        {
        }

        public GameSave(Stats stats, Tetris tet)
        {
            Stats = stats;
            Tetris = tet;
        }

        #region serialization

        public GameSave(SerializationInfo info, StreamingContext context)
        {
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
        }

        public override string ToString()
        {
            var serialization = new Serialize();
            return serialization.SerializeObject(this, typeof(GameSave));
        }

        public static GameSave FromString(string xmlString)
        {
            var xs = new XmlSerializer(typeof(GameSave));
            var memoryStream = new MemoryStream(Serialize.StringToUTF8ByteArray(xmlString));
            var xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
            return (GameSave) xs.Deserialize(memoryStream);
        }

        #endregion
    }
}