using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;

namespace NPOI.Util
{
	// Token: 0x0200002B RID: 43
	public class DocumentHelper
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x000090EB File Offset: 0x000072EB
		private DocumentHelper()
		{
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000090F4 File Offset: 0x000072F4
		public static XPathDocument ReadDocument(Stream stream)
		{
			XmlReader reader = XmlReader.Create(stream, new XmlReaderSettings
			{
				ValidationFlags = XmlSchemaValidationFlags.None,
				ValidationType = ValidationType.None,
				XmlResolver = null,
				ProhibitDtd = true
			});
			return new XPathDocument(reader);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00009134 File Offset: 0x00007334
		public static XmlDocument LoadDocument(Stream stream)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationFlags = XmlSchemaValidationFlags.None;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.ProhibitDtd = true;
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			XmlDocument result;
			try
			{
				XmlReader reader = XmlReader.Create(stream, xmlReaderSettings);
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.XmlResolver = null;
				xmlDocument.PreserveWhitespace = true;
				xmlDocument.Load(reader);
				result = xmlDocument;
			}
			catch (XmlException)
			{
				stream.Position = 0L;
				using (StreamReader streamReader = new StreamReader(stream))
				{
					XmlDocument xmlDocument2 = new XmlDocument();
					xmlDocument2.XmlResolver = null;
					xmlDocument2.PreserveWhitespace = true;
					xmlDocument2.LoadXml(streamReader.ReadToEnd());
					result = xmlDocument2;
				}
			}
			return result;
		}
	}
}
