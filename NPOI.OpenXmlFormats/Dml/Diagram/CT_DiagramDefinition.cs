using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200006B RID: 107
	[DesignerCategory("code")]
	[XmlRoot("layoutDef", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_DiagramDefinition
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x0000AA58 File Offset: 0x00008C58
		public CT_DiagramDefinition()
		{
			this.layoutNodeField = new CT_LayoutNode();
			this.clrDataField = new CT_SampleData();
			this.styleDataField = new CT_SampleData();
			this.sampDataField = new CT_SampleData();
			this.catLstField = new List<CT_Category>();
			this.descField = new List<CT_Description>();
			this.titleField = new List<CT_Name>();
			this.uniqueIdField = "";
			this.minVerField = "http://schemas.openxmlformats.org/drawingml/2006/diagram";
			this.defStyleField = "";
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000AAD9 File Offset: 0x00008CD9
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0000AAE1 File Offset: 0x00008CE1
		[XmlElement("title", Order = 0)]
		public List<CT_Name> title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000AAEA File Offset: 0x00008CEA
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x0000AAF2 File Offset: 0x00008CF2
		[XmlElement("desc", Order = 1)]
		public List<CT_Description> desc
		{
			get
			{
				return this.descField;
			}
			set
			{
				this.descField = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0000AAFB File Offset: 0x00008CFB
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x0000AB03 File Offset: 0x00008D03
		[XmlArrayItem("cat", IsNullable = false)]
		[XmlArray(Order = 2)]
		public List<CT_Category> catLst
		{
			get
			{
				return this.catLstField;
			}
			set
			{
				this.catLstField = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000AB0C File Offset: 0x00008D0C
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x0000AB14 File Offset: 0x00008D14
		[XmlElement(Order = 3)]
		public CT_SampleData sampData
		{
			get
			{
				return this.sampDataField;
			}
			set
			{
				this.sampDataField = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000AB1D File Offset: 0x00008D1D
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x0000AB25 File Offset: 0x00008D25
		[XmlElement(Order = 4)]
		public CT_SampleData styleData
		{
			get
			{
				return this.styleDataField;
			}
			set
			{
				this.styleDataField = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000AB2E File Offset: 0x00008D2E
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0000AB36 File Offset: 0x00008D36
		[XmlElement(Order = 5)]
		public CT_SampleData clrData
		{
			get
			{
				return this.clrDataField;
			}
			set
			{
				this.clrDataField = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000AB3F File Offset: 0x00008D3F
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x0000AB47 File Offset: 0x00008D47
		[XmlElement(Order = 6)]
		public CT_LayoutNode layoutNode
		{
			get
			{
				return this.layoutNodeField;
			}
			set
			{
				this.layoutNodeField = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000AB50 File Offset: 0x00008D50
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0000AB58 File Offset: 0x00008D58
		[XmlElement(Order = 7)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000AB61 File Offset: 0x00008D61
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000AB69 File Offset: 0x00008D69
		[DefaultValue("")]
		[XmlAttribute]
		public string uniqueId
		{
			get
			{
				return this.uniqueIdField;
			}
			set
			{
				this.uniqueIdField = value;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000AB72 File Offset: 0x00008D72
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0000AB7A File Offset: 0x00008D7A
		[DefaultValue("http://schemas.openxmlformats.org/drawingml/2006/diagram")]
		[XmlAttribute]
		public string minVer
		{
			get
			{
				return this.minVerField;
			}
			set
			{
				this.minVerField = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000AB83 File Offset: 0x00008D83
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x0000AB8B File Offset: 0x00008D8B
		[XmlAttribute]
		[DefaultValue("")]
		public string defStyle
		{
			get
			{
				return this.defStyleField;
			}
			set
			{
				this.defStyleField = value;
			}
		}

		// Token: 0x04000289 RID: 649
		private List<CT_Name> titleField;

		// Token: 0x0400028A RID: 650
		private List<CT_Description> descField;

		// Token: 0x0400028B RID: 651
		private List<CT_Category> catLstField;

		// Token: 0x0400028C RID: 652
		private CT_SampleData sampDataField;

		// Token: 0x0400028D RID: 653
		private CT_SampleData styleDataField;

		// Token: 0x0400028E RID: 654
		private CT_SampleData clrDataField;

		// Token: 0x0400028F RID: 655
		private CT_LayoutNode layoutNodeField;

		// Token: 0x04000290 RID: 656
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000291 RID: 657
		private string uniqueIdField;

		// Token: 0x04000292 RID: 658
		private string minVerField;

		// Token: 0x04000293 RID: 659
		private string defStyleField;
	}
}
