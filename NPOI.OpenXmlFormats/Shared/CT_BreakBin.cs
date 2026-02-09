using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x0200019F RID: 415
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_BreakBin
	{
		// Token: 0x06000FF6 RID: 4086 RVA: 0x00022F10 File Offset: 0x00021110
		public static CT_BreakBin Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BreakBin ct_BreakBin = new CT_BreakBin();
			if (node.Attributes["m:val"] != null)
			{
				ct_BreakBin.val = (ST_BreakBin)Enum.Parse(typeof(ST_BreakBin), node.Attributes["m:val"].Value);
			}
			return ct_BreakBin;
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00022F6A File Offset: 0x0002116A
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00022FA3 File Offset: 0x000211A3
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00022FAB File Offset: 0x000211AB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_BreakBin val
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

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00022FB4 File Offset: 0x000211B4
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x00022FC2 File Offset: 0x000211C2
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valField != ST_BreakBin.NONE;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x040008D9 RID: 2265
		private ST_BreakBin valField;

		// Token: 0x040008DA RID: 2266
		private bool valFieldSpecified;
	}
}
