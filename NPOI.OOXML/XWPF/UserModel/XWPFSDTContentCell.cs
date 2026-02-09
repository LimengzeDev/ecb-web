using System;
using System.IO;
using System.Text;
using System.Xml;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D2 RID: 210
	public class XWPFSDTContentCell : ISDTContent
	{
		// Token: 0x06000B10 RID: 2832 RVA: 0x0002B694 File Offset: 0x00029894
		public XWPFSDTContentCell(CT_SdtContentCell sdtContentCell, XWPFTableRow xwpfTableRow, IBody part)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2 = 0;
			int num3 = 1;
			string s = sdtContentCell.ToString();
			using (StringReader stringReader = new StringReader(s))
			{
				XmlParserContext inputContext = new XmlParserContext(null, POIXMLDocumentPart.NamespaceManager, null, XmlSpace.Preserve);
				using (XmlReader xmlReader = XmlReader.Create(stringReader, null, inputContext))
				{
					while (xmlReader.Read() && num3 > 0)
					{
						if (xmlReader.NodeType == XmlNodeType.Text)
						{
							stringBuilder.Append(xmlReader.ReadContentAsString());
						}
						else if (this.IsStartToken(xmlReader, "tr"))
						{
							num = 0;
							num2 = 0;
						}
						else if (this.IsStartToken(xmlReader, "tc"))
						{
							if (num++ > 0)
							{
								stringBuilder.Append("\t");
							}
							num2 = 0;
						}
						else if (this.IsStartToken(xmlReader, "p") || this.IsStartToken(xmlReader, "tbl") || this.IsStartToken(xmlReader, "sdt"))
						{
							if (num2 > 0)
							{
								stringBuilder.Append("\n");
							}
							num2++;
						}
					}
				}
			}
			this.text = stringBuilder.ToString();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0002B7DC File Offset: 0x000299DC
		private bool IsStartToken(XmlReader cursor, string string1)
		{
			return cursor.IsStartElement() && cursor.LocalName == string1;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0002B7F9 File Offset: 0x000299F9
		private bool IsStartToken(object cursor, string string1)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x0002B800 File Offset: 0x00029A00
		public string Text
		{
			get
			{
				return this.text;
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0002B808 File Offset: 0x00029A08
		public override string ToString()
		{
			return this.Text;
		}

		// Token: 0x040003E0 RID: 992
		private string text = "";
	}
}
