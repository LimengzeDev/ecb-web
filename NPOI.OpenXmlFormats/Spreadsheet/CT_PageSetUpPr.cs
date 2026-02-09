using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004DC RID: 1244
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PageSetUpPr
	{
		// Token: 0x06003081 RID: 12417 RVA: 0x0007A730 File Offset: 0x00078930
		public static CT_PageSetUpPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PageSetUpPr
			{
				autoPageBreaks = XmlHelper.ReadBool(node.Attributes["autoPageBreaks"]),
				fitToPage = XmlHelper.ReadBool(node.Attributes["fitToPage"])
			};
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x0007A780 File Offset: 0x00078980
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "autoPageBreaks", this.autoPageBreaks, false);
			XmlHelper.WriteAttribute(sw, "fitToPage", this.fitToPage, false);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x0007A7DE File Offset: 0x000789DE
		public CT_PageSetUpPr()
		{
			this.autoPageBreaksField = true;
			this.fitToPageField = false;
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x0007A7F4 File Offset: 0x000789F4
		// (set) Token: 0x06003085 RID: 12421 RVA: 0x0007A7FC File Offset: 0x000789FC
		[DefaultValue(true)]
		public bool autoPageBreaks
		{
			get
			{
				return this.autoPageBreaksField;
			}
			set
			{
				this.autoPageBreaksField = value;
			}
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0007A805 File Offset: 0x00078A05
		// (set) Token: 0x06003087 RID: 12423 RVA: 0x0007A80D File Offset: 0x00078A0D
		[DefaultValue(false)]
		public bool fitToPage
		{
			get
			{
				return this.fitToPageField;
			}
			set
			{
				this.fitToPageField = value;
			}
		}

		// Token: 0x04001F47 RID: 8007
		private bool autoPageBreaksField;

		// Token: 0x04001F48 RID: 8008
		private bool fitToPageField;
	}
}
