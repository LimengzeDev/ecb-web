using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200024A RID: 586
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_PivotTableStyle
	{
		// Token: 0x06001832 RID: 6194 RVA: 0x0003A504 File Offset: 0x00038704
		public static CT_PivotTableStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotTableStyle ct_PivotTableStyle = new CT_PivotTableStyle();
			ct_PivotTableStyle.name = XmlHelper.ReadString(node.Attributes["name"]);
			if (node.Attributes["showRowHeaders"] != null)
			{
				ct_PivotTableStyle.showRowHeaders = XmlHelper.ReadBool(node.Attributes["showRowHeaders"]);
			}
			if (node.Attributes["showColHeaders"] != null)
			{
				ct_PivotTableStyle.showColHeaders = XmlHelper.ReadBool(node.Attributes["showColHeaders"]);
			}
			if (node.Attributes["showRowStripes"] != null)
			{
				ct_PivotTableStyle.showRowStripes = XmlHelper.ReadBool(node.Attributes["showRowStripes"]);
			}
			if (node.Attributes["showColStripes"] != null)
			{
				ct_PivotTableStyle.showColStripes = XmlHelper.ReadBool(node.Attributes["showColStripes"]);
			}
			if (node.Attributes["showLastColumn"] != null)
			{
				ct_PivotTableStyle.showLastColumn = XmlHelper.ReadBool(node.Attributes["showLastColumn"]);
			}
			return ct_PivotTableStyle;
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x0003A61C File Offset: 0x0003881C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "showRowHeaders", this.showRowHeaders);
			XmlHelper.WriteAttribute(sw, "showColHeaders", this.showColHeaders);
			XmlHelper.WriteAttribute(sw, "showRowStripes", this.showRowStripes);
			XmlHelper.WriteAttribute(sw, "showColStripes", this.showColStripes);
			XmlHelper.WriteAttribute(sw, "showLastColumn", this.showLastColumn);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x0003A6BC File Offset: 0x000388BC
		// (set) Token: 0x06001835 RID: 6197 RVA: 0x0003A6C4 File Offset: 0x000388C4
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

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x0003A6CD File Offset: 0x000388CD
		// (set) Token: 0x06001837 RID: 6199 RVA: 0x0003A6D5 File Offset: 0x000388D5
		[XmlAttribute]
		public bool showRowHeaders
		{
			get
			{
				return this.showRowHeadersField;
			}
			set
			{
				this.showRowHeadersField = value;
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x0003A6DE File Offset: 0x000388DE
		// (set) Token: 0x06001839 RID: 6201 RVA: 0x0003A6E6 File Offset: 0x000388E6
		[XmlIgnore]
		public bool showRowHeadersSpecified
		{
			get
			{
				return this.showRowHeadersFieldSpecified;
			}
			set
			{
				this.showRowHeadersFieldSpecified = value;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x0003A6EF File Offset: 0x000388EF
		// (set) Token: 0x0600183B RID: 6203 RVA: 0x0003A6F7 File Offset: 0x000388F7
		[XmlAttribute]
		public bool showColHeaders
		{
			get
			{
				return this.showColHeadersField;
			}
			set
			{
				this.showColHeadersField = value;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x0003A700 File Offset: 0x00038900
		// (set) Token: 0x0600183D RID: 6205 RVA: 0x0003A708 File Offset: 0x00038908
		[XmlIgnore]
		public bool showColHeadersSpecified
		{
			get
			{
				return this.showColHeadersFieldSpecified;
			}
			set
			{
				this.showColHeadersFieldSpecified = value;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x0003A711 File Offset: 0x00038911
		// (set) Token: 0x0600183F RID: 6207 RVA: 0x0003A719 File Offset: 0x00038919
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

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x0003A722 File Offset: 0x00038922
		// (set) Token: 0x06001841 RID: 6209 RVA: 0x0003A72A File Offset: 0x0003892A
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

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001842 RID: 6210 RVA: 0x0003A733 File Offset: 0x00038933
		// (set) Token: 0x06001843 RID: 6211 RVA: 0x0003A73B File Offset: 0x0003893B
		[XmlAttribute]
		public bool showColStripes
		{
			get
			{
				return this.showColStripesField;
			}
			set
			{
				this.showColStripesField = value;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x0003A744 File Offset: 0x00038944
		// (set) Token: 0x06001845 RID: 6213 RVA: 0x0003A74C File Offset: 0x0003894C
		[XmlIgnore]
		public bool showColStripesSpecified
		{
			get
			{
				return this.showColStripesFieldSpecified;
			}
			set
			{
				this.showColStripesFieldSpecified = value;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x0003A755 File Offset: 0x00038955
		// (set) Token: 0x06001847 RID: 6215 RVA: 0x0003A75D File Offset: 0x0003895D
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

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001848 RID: 6216 RVA: 0x0003A766 File Offset: 0x00038966
		// (set) Token: 0x06001849 RID: 6217 RVA: 0x0003A76E File Offset: 0x0003896E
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

		// Token: 0x04000CEB RID: 3307
		private string nameField;

		// Token: 0x04000CEC RID: 3308
		private bool showRowHeadersField;

		// Token: 0x04000CED RID: 3309
		private bool showRowHeadersFieldSpecified;

		// Token: 0x04000CEE RID: 3310
		private bool showColHeadersField;

		// Token: 0x04000CEF RID: 3311
		private bool showColHeadersFieldSpecified;

		// Token: 0x04000CF0 RID: 3312
		private bool showRowStripesField;

		// Token: 0x04000CF1 RID: 3313
		private bool showRowStripesFieldSpecified;

		// Token: 0x04000CF2 RID: 3314
		private bool showColStripesField;

		// Token: 0x04000CF3 RID: 3315
		private bool showColStripesFieldSpecified;

		// Token: 0x04000CF4 RID: 3316
		private bool showLastColumnField;

		// Token: 0x04000CF5 RID: 3317
		private bool showLastColumnFieldSpecified;
	}
}
