using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace YunEdu.Common
{
	// Token: 0x02000041 RID: 65
	public sealed class Serialize<T>
	{
		// Token: 0x0600023A RID: 570 RVA: 0x00017A38 File Offset: 0x00016A38
		public T DeserializeField(string xmlField)
		{
			T result = default(T);
			bool flag = !string.IsNullOrEmpty(xmlField);
			if (flag)
			{
				try
				{
					TextReader textReader = new StringReader(xmlField);
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
					result = (T)((object)xmlSerializer.Deserialize(textReader));
					textReader.Close();
					return result;
				}
				catch (InvalidOperationException)
				{
					return default(T);
				}
			}
			return default(T);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00017AC0 File Offset: 0x00016AC0
		public List<T> DeserializeFieldList(string xmlFieldList)
		{
			List<T> result = new List<T>();
			bool flag = !string.IsNullOrEmpty(xmlFieldList);
			if (flag)
			{
				TextReader textReader = new StringReader(xmlFieldList);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<T>));
				result = (List<T>)xmlSerializer.Deserialize(textReader);
				textReader.Close();
			}
			return result;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00017B18 File Offset: 0x00016B18
		public string SerializeField(T value)
		{
			XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
			xmlSerializerNamespaces.Add(string.Empty, string.Empty);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			StringWriter stringWriter = new StringWriter(new StringBuilder(), CultureInfo.CurrentCulture);
			xmlSerializer.Serialize(stringWriter, value, xmlSerializerNamespaces);
			string result = stringWriter.ToString();
			stringWriter.Close();
			return result;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00017B84 File Offset: 0x00016B84
		public string SerializeFieldList(IList<T> list)
		{
			XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
			xmlSerializerNamespaces.Add(string.Empty, string.Empty);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<T>));
			StringWriter stringWriter = new StringWriter(new StringBuilder(), CultureInfo.CurrentCulture);
			xmlSerializer.Serialize(stringWriter, list, xmlSerializerNamespaces);
			string result = stringWriter.ToString();
			stringWriter.Close();
			return result;
		}
	}
}
