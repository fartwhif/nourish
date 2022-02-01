using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace nourish.tris
{
    public class Serialize
    {
        public string SerializeObject(object pObject, Type Type_)
        {
            string XmlizedString = null;
            var memoryStream = new MemoryStream();
            XmlSerializer xs = null;
            xs = new XmlSerializer(pObject.GetType());
            var settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.IndentChars = "\t";
            settings.ConformanceLevel = ConformanceLevel.Document;
            settings.CheckCharacters = true;
            settings.Encoding = new UTF8Encoding(false, false);
            settings.NewLineChars = Environment.NewLine;
            settings.NewLineHandling = NewLineHandling.Replace;
            settings.OmitXmlDeclaration = true;
            var Writer = XmlWriter.Create(memoryStream, settings);
            xs.Serialize(Writer, pObject);
            Writer.Flush();
            XmlizedString = UTF8ByteArrayToString(memoryStream.ToArray());
            return XmlizedString;
        }

        public static string StaticallySerializeObject(object pObject, Type Type_)
        {
            string XmlizedString = null;
            var memoryStream = new MemoryStream();
            XmlSerializer xs = null;
            //XmlSerializer[] xs2 = null;
            //xs2 = XmlSerializer.FromTypes(new Type[] { pObject.GetType() });
            //xs = xs2[0];
            xs = new XmlSerializer(pObject.GetType());
            var settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.IndentChars = "\t";
            settings.ConformanceLevel = ConformanceLevel.Document;
            settings.CheckCharacters = true;
            settings.Encoding = new UTF8Encoding(false, false);
            settings.NewLineChars = Environment.NewLine;
            settings.NewLineHandling = NewLineHandling.Replace;
            settings.OmitXmlDeclaration = true;
            var Writer = XmlWriter.Create(memoryStream, settings);
            xs.Serialize(Writer, pObject);
            Writer.Flush();
            XmlizedString = UTF8ByteArrayToString(memoryStream.ToArray());
            return XmlizedString;
        }

        public static string UTF8ByteArrayToString(byte[] characters)
        {
            var encoding = new UTF8Encoding();
            var constructedString = encoding.GetString(characters);
            return constructedString;
        }

        public static byte[] StringToUTF8ByteArray(string pXmlString)
        {
            var encoding = new UTF8Encoding();
            var byteArray = encoding.GetBytes(pXmlString);
            return byteArray;
        }
    }
}