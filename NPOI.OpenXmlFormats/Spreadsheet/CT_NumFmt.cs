using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000275 RID: 629
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_NumFmt
	{
		// Token: 0x06001B67 RID: 7015 RVA: 0x00041AEC File Offset: 0x0003FCEC
		public static CT_NumFmt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_NumFmt
			{
				numFmtId = XmlHelper.ReadUInt(node.Attributes["numFmtId"]),
				formatCode = XmlHelper.ReadString(node.Attributes["formatCode"])
			};
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x00041B3C File Offset: 0x0003FD3C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "numFmtId", this.numFmtId, true);
			XmlHelper.WriteAttribute(sw, "formatCode", this.formatCode);
			sw.Write("/>");
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x00041B8A File Offset: 0x0003FD8A
		// (set) Token: 0x06001B6A RID: 7018 RVA: 0x00041B92 File Offset: 0x0003FD92
		[XmlAttribute]
		public uint numFmtId
		{
			get
			{
				return this.numFmtIdField;
			}
			set
			{
				this.numFmtIdField = value;
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x00041B9B File Offset: 0x0003FD9B
		// (set) Token: 0x06001B6C RID: 7020 RVA: 0x00041BA3 File Offset: 0x0003FDA3
		[XmlAttribute]
		public string formatCode
		{
			get
			{
				return this.formatCodeField;
			}
			set
			{
				this.formatCodeField = value;
			}
		}

		// Token: 0x04000E66 RID: 3686
		private uint numFmtIdField;

		// Token: 0x04000E67 RID: 3687
		private string formatCodeField;
	}
}
