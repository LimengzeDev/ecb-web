using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Utilities
{
	// Token: 0x02000057 RID: 87
	public sealed class XmlUtility
	{
		// Token: 0x060001EA RID: 490 RVA: 0x000075F4 File Offset: 0x000057F4
		public static string SerializeToXML(object obj)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.Encoding = Encoding.Default;
			MemoryStream memoryStream = new MemoryStream();
			using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings))
			{
				XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add("", "");
				XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
				xmlSerializer.Serialize(xmlWriter, obj, xmlSerializerNamespaces);
			}
			return Encoding.Default.GetString(memoryStream.ToArray());
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00007680 File Offset: 0x00005880
		public static T DeserializeFromXML<T>(string xml)
		{
			T result;
			using (StringReader stringReader = new StringReader(xml))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				T t = (T)((object)xmlSerializer.Deserialize(stringReader));
				result = t;
			}
			return result;
		}
	}
}
