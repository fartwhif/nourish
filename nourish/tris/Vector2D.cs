using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace nourish.tris
{
    public class Vector2D : ISerializable
    {
        public int X;
        public int Y;

        public Vector2D()
        {
        }

        public Vector2D(int X, int Y)
        {
            this.X = X;
            this.Y = Y;
        }

        public Vector2D(SerializationInfo info, StreamingContext ctxt)
        {
        }

        public void GetObjectData(SerializationInfo info, StreamingContext ctxt)
        {
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            if (obj.GetType() == typeof(Vector2D))
                if (((Vector2D) obj).X == X && ((Vector2D) obj).Y == Y)
                    return true;
            return false;
        }

        public override string ToString()
        {
            var Serialization = new Serialize();
            return Serialization.SerializeObject(this, typeof(Vector2D));
        }

        public static Vector2D FromString(string XmlString)
        {
            var s = string.Empty;
            return FromString(XmlString, ref s);
        }

        public static Vector2D FromString(string XmlString, ref string TargetString)
        {
            var xs = new XmlSerializer(typeof(Vector2D));
            var memoryStream = new MemoryStream(Serialize.StringToUTF8ByteArray(XmlString));
            var xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
            return (Vector2D) xs.Deserialize(memoryStream);
        }
    }
}