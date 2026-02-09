using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200058B RID: 1419
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FontScheme
	{
		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x0600383B RID: 14395 RVA: 0x0008856D File Offset: 0x0008676D
		// (set) Token: 0x0600383C RID: 14396 RVA: 0x00088575 File Offset: 0x00086775
		[XmlAttribute]
		public ST_FontScheme val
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

		// Token: 0x0600383D RID: 14397 RVA: 0x00088580 File Offset: 0x00086780
		public static CT_FontScheme Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FontScheme ct_FontScheme = new CT_FontScheme();
			if (node.Attributes["val"] != null)
			{
				ct_FontScheme.val = (ST_FontScheme)Enum.Parse(typeof(ST_FontScheme), node.Attributes["val"].Value);
			}
			return ct_FontScheme;
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x000885DA File Offset: 0x000867DA
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x04002381 RID: 9089
		private ST_FontScheme valField;
	}
}
