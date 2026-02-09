using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000258 RID: 600
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_TableStyleInfo
	{
		// Token: 0x0600193D RID: 6461 RVA: 0x0003CA14 File Offset: 0x0003AC14
		public static CT_TableStyleInfo Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableStyleInfo ct_TableStyleInfo = new CT_TableStyleInfo();
			ct_TableStyleInfo.name = XmlHelper.ReadString(node.Attributes["name"]);
			if (node.Attributes["showFirstColumn"] != null)
			{
				ct_TableStyleInfo.showFirstColumn = XmlHelper.ReadBool(node.Attributes["showFirstColumn"]);
			}
			if (node.Attributes["showLastColumn"] != null)
			{
				ct_TableStyleInfo.showLastColumn = XmlHelper.ReadBool(node.Attributes["showLastColumn"]);
			}
			if (node.Attributes["showRowStripes"] != null)
			{
				ct_TableStyleInfo.showRowStripes = XmlHelper.ReadBool(node.Attributes["showRowStripes"]);
			}
			if (node.Attributes["showColumnStripes"] != null)
			{
				ct_TableStyleInfo.showColumnStripes = XmlHelper.ReadBool(node.Attributes["showColumnStripes"]);
			}
			return ct_TableStyleInfo;
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x0003CAFC File Offset: 0x0003ACFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "showFirstColumn", this.showFirstColumn);
			XmlHelper.WriteAttribute(sw, "showLastColumn", this.showLastColumn);
			XmlHelper.WriteAttribute(sw, "showRowStripes", this.showRowStripes);
			XmlHelper.WriteAttribute(sw, "showColumnStripes", this.showColumnStripes);
			sw.Write("/>");
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x0003CB7A File Offset: 0x0003AD7A
		// (set) Token: 0x06001940 RID: 6464 RVA: 0x0003CB82 File Offset: 0x0003AD82
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x0003CB8B File Offset: 0x0003AD8B
		// (set) Token: 0x06001942 RID: 6466 RVA: 0x0003CB93 File Offset: 0x0003AD93
		[XmlAttribute]
		public bool showFirstColumn
		{
			get
			{
				return this.showFirstColumnField;
			}
			set
			{
				this.showFirstColumnField = value;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x0003CB9C File Offset: 0x0003AD9C
		// (set) Token: 0x06001944 RID: 6468 RVA: 0x0003CBA4 File Offset: 0x0003ADA4
		[XmlIgnore]
		public bool showFirstColumnSpecified
		{
			get
			{
				return this.showFirstColumnFieldSpecified;
			}
			set
			{
				this.showFirstColumnFieldSpecified = value;
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x0003CBAD File Offset: 0x0003ADAD
		// (set) Token: 0x06001946 RID: 6470 RVA: 0x0003CBB5 File Offset: 0x0003ADB5
		[XmlAttribute]
		public bool showLastColumn
		{
			get
			{
				return this.showLastColumnField;
			}
			set
			{
				this.showLastColumnField = value;
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x0003CBBE File Offset: 0x0003ADBE
		// (set) Token: 0x06001948 RID: 6472 RVA: 0x0003CBC6 File Offset: 0x0003ADC6
		[XmlIgnore]
		public bool showLastColumnSpecified
		{
			get
			{
				return this.showLastColumnFieldSpecified;
			}
			set
			{
				this.showLastColumnFieldSpecified = value;
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x0003CBCF File Offset: 0x0003ADCF
		// (set) Token: 0x0600194A RID: 6474 RVA: 0x0003CBD7 File Offset: 0x0003ADD7
		[XmlAttribute]
		public bool showRowStripes
		{
			get
			{
				return this.showRowStripesField;
			}
			set
			{
				this.showRowStripesField = value;
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x0003CBE0 File Offset: 0x0003ADE0
		// (set) Token: 0x0600194C RID: 6476 RVA: 0x0003CBE8 File Offset: 0x0003ADE8
		[XmlIgnore]
		public bool showRowStripesSpecified
		{
			get
			{
				return this.showRowStripesFieldSpecified;
			}
			set
			{
				this.showRowStripesFieldSpecified = value;
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x0003CBF1 File Offset: 0x0003ADF1
		// (set) Token: 0x0600194E RID: 6478 RVA: 0x0003CBF9 File Offset: 0x0003ADF9
		[XmlAttribute]
		public bool showColumnStripes
		{
			get
			{
				return this.showColumnStripesField;
			}
			set
			{
				this.showColumnStripesField = value;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x0003CC02 File Offset: 0x0003AE02
		// (set) Token: 0x06001950 RID: 6480 RVA: 0x0003CC0A File Offset: 0x0003AE0A
		[XmlIgnore]
		public bool showColumnStripesSpecified
		{
			get
			{
				return this.showColumnStripesFieldSpecified;
			}
			set
			{
				this.showColumnStripesFieldSpecified = value;
			}
		}

		// Token: 0x04000D9D RID: 3485
		private string nameField;

		// Token: 0x04000D9E RID: 3486
		private bool showFirstColumnField;

		// Token: 0x04000D9F RID: 3487
		private bool showFirstColumnFieldSpecified;

		// Token: 0x04000DA0 RID: 3488
		private bool showLastColumnField;

		// Token: 0x04000DA1 RID: 3489
		private bool showLastColumnFieldSpecified;

		// Token: 0x04000DA2 RID: 3490
		private bool showRowStripesField;

		// Token: 0x04000DA3 RID: 3491
		private bool showRowStripesFieldSpecified;

		// Token: 0x04000DA4 RID: 3492
		private bool showColumnStripesField;

		// Token: 0x04000DA5 RID: 3493
		private bool showColumnStripesFieldSpecified;
	}
}
