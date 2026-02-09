using System;
using System.IO;
using System.Text;
using System.Xml;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000574 RID: 1396
	public class SstDocument
	{
		// Token: 0x06003785 RID: 14213 RVA: 0x00086E0E File Offset: 0x0008500E
		public SstDocument()
		{
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x00086E16 File Offset: 0x00085016
		public SstDocument(CT_Sst sst)
		{
			this.sst = sst;
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x00086E25 File Offset: 0x00085025
		public void AddNewSst()
		{
			this.sst = new CT_Sst();
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x00086E32 File Offset: 0x00085032
		public CT_Sst GetSst()
		{
			return this.sst;
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x00086E3C File Offset: 0x0008503C
		public static SstDocument Parse(XmlDocument xml, XmlNamespaceManager namespaceManager)
		{
			SstDocument result;
			try
			{
				SstDocument sstDocument = new SstDocument();
				sstDocument.AddNewSst();
				CT_Sst ct_Sst = sstDocument.GetSst();
				ct_Sst.count = XmlHelper.ReadInt(xml.DocumentElement.Attributes["count"]);
				ct_Sst.uniqueCount = XmlHelper.ReadInt(xml.DocumentElement.Attributes["uniqueCount"]);
				XmlNodeList xmlNodeList = xml.SelectNodes("//d:sst/d:si", namespaceManager);
				if (xmlNodeList != null)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode node = (XmlNode)obj;
						CT_Rst item = CT_Rst.Parse(node, namespaceManager);
						sstDocument.sst.si.Add(item);
					}
				}
				result = sstDocument;
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
			return result;
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x00086F30 File Offset: 0x00085130
		public void Save(Stream stream)
		{
			StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
			streamWriter.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\" ?><sst xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" count=\"{0}\" uniqueCount=\"{1}\">", this.GetSst().count, this.GetSst().uniqueCount);
			foreach (CT_Rst ct_Rst in this.GetSst().si)
			{
				ct_Rst.Write(streamWriter, "si");
			}
			streamWriter.Write("</sst>");
			streamWriter.Flush();
		}

		// Token: 0x04002337 RID: 9015
		private CT_Sst sst;
	}
}
