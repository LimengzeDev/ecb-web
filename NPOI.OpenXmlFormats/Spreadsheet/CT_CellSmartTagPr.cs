using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000518 RID: 1304
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellSmartTagPr
	{
		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x060033CA RID: 13258 RVA: 0x00082438 File Offset: 0x00080638
		// (set) Token: 0x060033CB RID: 13259 RVA: 0x00082440 File Offset: 0x00080640
		public string key
		{
			get
			{
				return this.keyField;
			}
			set
			{
				this.keyField = value;
			}
		}

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x00082449 File Offset: 0x00080649
		// (set) Token: 0x060033CD RID: 13261 RVA: 0x00082451 File Offset: 0x00080651
		public string val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x0008245C File Offset: 0x0008065C
		public static CT_CellSmartTagPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_CellSmartTagPr
			{
				key = XmlHelper.ReadString(node.Attributes["key"]),
				val = XmlHelper.ReadString(node.Attributes["val"])
			};
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x000824AC File Offset: 0x000806AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "key", this.key);
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002117 RID: 8471
		private string keyField;

		// Token: 0x04002118 RID: 8472
		private string valField;
	}
}
