using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004FC RID: 1276
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PageSetup
	{
		// Token: 0x060032A8 RID: 12968 RVA: 0x0007F46C File Offset: 0x0007D66C
		public CT_PageSetup()
		{
			this.paperSizeField = 1U;
			this.scaleField = 100U;
			this.firstPageNumberField = 1U;
			this.fitToWidthField = 1U;
			this.fitToHeightField = 1U;
			this.pageOrderField = ST_PageOrder.downThenOver;
			this.orientationField = ST_Orientation.@default;
			this.usePrinterDefaultsField = true;
			this.blackAndWhiteField = false;
			this.draftField = false;
			this.cellCommentsField = ST_CellComments.none;
			this.useFirstPageNumberField = false;
			this.errorsField = ST_PrintError.displayed;
			this.horizontalDpiField = 600U;
			this.verticalDpiField = 600U;
			this.copiesField = 1U;
		}

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x060032A9 RID: 12969 RVA: 0x0007F4F8 File Offset: 0x0007D6F8
		// (set) Token: 0x060032AA RID: 12970 RVA: 0x0007F500 File Offset: 0x0007D700
		[XmlAttribute]
		[DefaultValue(typeof(uint), "1")]
		public uint paperSize
		{
			get
			{
				return this.paperSizeField;
			}
			set
			{
				this.paperSizeField = value;
			}
		}

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x060032AB RID: 12971 RVA: 0x0007F509 File Offset: 0x0007D709
		// (set) Token: 0x060032AC RID: 12972 RVA: 0x0007F511 File Offset: 0x0007D711
		[DefaultValue(typeof(uint), "100")]
		[XmlAttribute]
		public uint scale
		{
			get
			{
				return this.scaleField;
			}
			set
			{
				this.scaleField = value;
			}
		}

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x060032AD RID: 12973 RVA: 0x0007F51A File Offset: 0x0007D71A
		// (set) Token: 0x060032AE RID: 12974 RVA: 0x0007F522 File Offset: 0x0007D722
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint firstPageNumber
		{
			get
			{
				return this.firstPageNumberField;
			}
			set
			{
				this.firstPageNumberField = value;
			}
		}

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x060032AF RID: 12975 RVA: 0x0007F52B File Offset: 0x0007D72B
		// (set) Token: 0x060032B0 RID: 12976 RVA: 0x0007F533 File Offset: 0x0007D733
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint fitToWidth
		{
			get
			{
				return this.fitToWidthField;
			}
			set
			{
				this.fitToWidthField = value;
			}
		}

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x0007F53C File Offset: 0x0007D73C
		// (set) Token: 0x060032B2 RID: 12978 RVA: 0x0007F544 File Offset: 0x0007D744
		[XmlAttribute]
		[DefaultValue(typeof(uint), "1")]
		public uint fitToHeight
		{
			get
			{
				return this.fitToHeightField;
			}
			set
			{
				this.fitToHeightField = value;
			}
		}

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x060032B3 RID: 12979 RVA: 0x0007F54D File Offset: 0x0007D74D
		// (set) Token: 0x060032B4 RID: 12980 RVA: 0x0007F555 File Offset: 0x0007D755
		[DefaultValue(ST_PageOrder.downThenOver)]
		[XmlAttribute]
		public ST_PageOrder pageOrder
		{
			get
			{
				return this.pageOrderField;
			}
			set
			{
				this.pageOrderField = value;
			}
		}

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x0007F55E File Offset: 0x0007D75E
		// (set) Token: 0x060032B6 RID: 12982 RVA: 0x0007F566 File Offset: 0x0007D766
		[XmlAttribute]
		[DefaultValue(ST_Orientation.@default)]
		public ST_Orientation orientation
		{
			get
			{
				return this.orientationField;
			}
			set
			{
				this.orientationField = value;
			}
		}

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x0007F56F File Offset: 0x0007D76F
		// (set) Token: 0x060032B8 RID: 12984 RVA: 0x0007F577 File Offset: 0x0007D777
		[XmlAttribute]
		[DefaultValue(true)]
		public bool usePrinterDefaults
		{
			get
			{
				return this.usePrinterDefaultsField;
			}
			set
			{
				this.usePrinterDefaultsField = value;
			}
		}

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x060032B9 RID: 12985 RVA: 0x0007F580 File Offset: 0x0007D780
		// (set) Token: 0x060032BA RID: 12986 RVA: 0x0007F588 File Offset: 0x0007D788
		[XmlAttribute]
		[DefaultValue(false)]
		public bool blackAndWhite
		{
			get
			{
				return this.blackAndWhiteField;
			}
			set
			{
				this.blackAndWhiteField = value;
			}
		}

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x0007F591 File Offset: 0x0007D791
		// (set) Token: 0x060032BC RID: 12988 RVA: 0x0007F599 File Offset: 0x0007D799
		[XmlAttribute]
		[DefaultValue(false)]
		public bool draft
		{
			get
			{
				return this.draftField;
			}
			set
			{
				this.draftField = value;
			}
		}

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x060032BD RID: 12989 RVA: 0x0007F5A2 File Offset: 0x0007D7A2
		// (set) Token: 0x060032BE RID: 12990 RVA: 0x0007F5AA File Offset: 0x0007D7AA
		[DefaultValue(ST_CellComments.none)]
		[XmlAttribute]
		public ST_CellComments cellComments
		{
			get
			{
				return this.cellCommentsField;
			}
			set
			{
				this.cellCommentsField = value;
			}
		}

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x060032BF RID: 12991 RVA: 0x0007F5B3 File Offset: 0x0007D7B3
		// (set) Token: 0x060032C0 RID: 12992 RVA: 0x0007F5BB File Offset: 0x0007D7BB
		[XmlAttribute]
		[DefaultValue(false)]
		public bool useFirstPageNumber
		{
			get
			{
				return this.useFirstPageNumberField;
			}
			set
			{
				this.useFirstPageNumberField = value;
			}
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x060032C1 RID: 12993 RVA: 0x0007F5C4 File Offset: 0x0007D7C4
		// (set) Token: 0x060032C2 RID: 12994 RVA: 0x0007F5CC File Offset: 0x0007D7CC
		[DefaultValue(ST_PrintError.displayed)]
		[XmlAttribute]
		public ST_PrintError errors
		{
			get
			{
				return this.errorsField;
			}
			set
			{
				this.errorsField = value;
			}
		}

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x060032C3 RID: 12995 RVA: 0x0007F5D5 File Offset: 0x0007D7D5
		// (set) Token: 0x060032C4 RID: 12996 RVA: 0x0007F5DD File Offset: 0x0007D7DD
		[XmlAttribute]
		[DefaultValue(typeof(uint), "600")]
		public uint horizontalDpi
		{
			get
			{
				return this.horizontalDpiField;
			}
			set
			{
				this.horizontalDpiField = value;
			}
		}

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x060032C5 RID: 12997 RVA: 0x0007F5E6 File Offset: 0x0007D7E6
		// (set) Token: 0x060032C6 RID: 12998 RVA: 0x0007F5EE File Offset: 0x0007D7EE
		[XmlAttribute]
		[DefaultValue(typeof(uint), "600")]
		public uint verticalDpi
		{
			get
			{
				return this.verticalDpiField;
			}
			set
			{
				this.verticalDpiField = value;
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x060032C7 RID: 12999 RVA: 0x0007F5F7 File Offset: 0x0007D7F7
		// (set) Token: 0x060032C8 RID: 13000 RVA: 0x0007F5FF File Offset: 0x0007D7FF
		[XmlAttribute]
		[DefaultValue(typeof(uint), "1")]
		public uint copies
		{
			get
			{
				return this.copiesField;
			}
			set
			{
				this.copiesField = value;
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x060032C9 RID: 13001 RVA: 0x0007F608 File Offset: 0x0007D808
		// (set) Token: 0x060032CA RID: 13002 RVA: 0x0007F610 File Offset: 0x0007D810
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x0007F61C File Offset: 0x0007D81C
		public static CT_PageSetup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageSetup ct_PageSetup = new CT_PageSetup();
			ct_PageSetup.paperSize = XmlHelper.ReadUInt(node.Attributes["paperSize"]);
			ct_PageSetup.scale = XmlHelper.ReadUInt(node.Attributes["scale"]);
			ct_PageSetup.firstPageNumber = XmlHelper.ReadUInt(node.Attributes["firstPageNumber"]);
			ct_PageSetup.fitToWidth = XmlHelper.ReadUInt(node.Attributes["fitToWidth"]);
			ct_PageSetup.fitToHeight = XmlHelper.ReadUInt(node.Attributes["fitToHeight"]);
			if (node.Attributes["pageOrder"] != null)
			{
				ct_PageSetup.pageOrder = (ST_PageOrder)Enum.Parse(typeof(ST_PageOrder), node.Attributes["pageOrder"].Value);
			}
			if (node.Attributes["orientation"] != null)
			{
				ct_PageSetup.orientation = (ST_Orientation)Enum.Parse(typeof(ST_Orientation), node.Attributes["orientation"].Value);
			}
			if (node.Attributes["usePrinterDefaults"] == null)
			{
				ct_PageSetup.usePrinterDefaults = true;
			}
			else
			{
				ct_PageSetup.usePrinterDefaults = XmlHelper.ReadBool(node.Attributes["usePrinterDefaults"]);
			}
			ct_PageSetup.blackAndWhite = XmlHelper.ReadBool(node.Attributes["blackAndWhite"]);
			ct_PageSetup.draft = XmlHelper.ReadBool(node.Attributes["draft"]);
			if (node.Attributes["cellComments"] != null)
			{
				ct_PageSetup.cellComments = (ST_CellComments)Enum.Parse(typeof(ST_CellComments), node.Attributes["cellComments"].Value);
			}
			ct_PageSetup.useFirstPageNumber = XmlHelper.ReadBool(node.Attributes["useFirstPageNumber"]);
			if (node.Attributes["errors"] != null)
			{
				ct_PageSetup.errors = (ST_PrintError)Enum.Parse(typeof(ST_PrintError), node.Attributes["errors"].Value);
			}
			ct_PageSetup.horizontalDpi = XmlHelper.ReadUInt(node.Attributes["horizontalDpi"]);
			ct_PageSetup.verticalDpi = XmlHelper.ReadUInt(node.Attributes["verticalDpi"]);
			ct_PageSetup.copies = XmlHelper.ReadUInt(node.Attributes["copies"]);
			ct_PageSetup.id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"]);
			return ct_PageSetup;
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x0007F8B8 File Offset: 0x0007DAB8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "paperSize", this.paperSize);
			XmlHelper.WriteAttribute(sw, "scale", this.scale);
			XmlHelper.WriteAttribute(sw, "firstPageNumber", this.firstPageNumber);
			XmlHelper.WriteAttribute(sw, "fitToWidth", this.fitToWidth);
			XmlHelper.WriteAttribute(sw, "fitToHeight", this.fitToHeight, true);
			if (this.pageOrder != ST_PageOrder.downThenOver)
			{
				XmlHelper.WriteAttribute(sw, "pageOrder", this.pageOrder.ToString());
			}
			XmlHelper.WriteAttribute(sw, "orientation", this.orientation.ToString());
			if (!this.usePrinterDefaults)
			{
				XmlHelper.WriteAttribute(sw, "usePrinterDefaults", this.usePrinterDefaults);
			}
			XmlHelper.WriteAttribute(sw, "blackAndWhite", this.blackAndWhite, false);
			XmlHelper.WriteAttribute(sw, "draft", this.draft, false);
			if (this.cellComments != ST_CellComments.none)
			{
				XmlHelper.WriteAttribute(sw, "cellComments", this.cellComments.ToString());
			}
			XmlHelper.WriteAttribute(sw, "useFirstPageNumber", this.useFirstPageNumber, false);
			if (this.errors != ST_PrintError.displayed)
			{
				XmlHelper.WriteAttribute(sw, "errors", this.errors.ToString());
			}
			XmlHelper.WriteAttribute(sw, "horizontalDpi", this.horizontalDpi);
			XmlHelper.WriteAttribute(sw, "verticalDpi", this.verticalDpi);
			XmlHelper.WriteAttribute(sw, "copies", this.copies);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write("/>");
		}

		// Token: 0x04002040 RID: 8256
		private uint paperSizeField;

		// Token: 0x04002041 RID: 8257
		private uint scaleField;

		// Token: 0x04002042 RID: 8258
		private uint firstPageNumberField;

		// Token: 0x04002043 RID: 8259
		private uint fitToWidthField;

		// Token: 0x04002044 RID: 8260
		private uint fitToHeightField;

		// Token: 0x04002045 RID: 8261
		private ST_PageOrder pageOrderField;

		// Token: 0x04002046 RID: 8262
		private ST_Orientation orientationField;

		// Token: 0x04002047 RID: 8263
		private bool usePrinterDefaultsField;

		// Token: 0x04002048 RID: 8264
		private bool blackAndWhiteField;

		// Token: 0x04002049 RID: 8265
		private bool draftField;

		// Token: 0x0400204A RID: 8266
		private ST_CellComments cellCommentsField;

		// Token: 0x0400204B RID: 8267
		private bool useFirstPageNumberField;

		// Token: 0x0400204C RID: 8268
		private ST_PrintError errorsField;

		// Token: 0x0400204D RID: 8269
		private uint horizontalDpiField;

		// Token: 0x0400204E RID: 8270
		private uint verticalDpiField;

		// Token: 0x0400204F RID: 8271
		private uint copiesField;

		// Token: 0x04002050 RID: 8272
		private string idField;
	}
}
