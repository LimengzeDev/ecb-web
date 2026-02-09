using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200006C RID: 108
	[XmlRoot("layoutDefHdr", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_DiagramDefinitionHeader
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0000AB94 File Offset: 0x00008D94
		public CT_DiagramDefinitionHeader()
		{
			this.catLstField = new List<CT_Category>();
			this.descField = new List<CT_Description>();
			this.titleField = new List<CT_Name>();
			this.minVerField = "http://schemas.openxmlformats.org/drawingml/2006/diagram";
			this.defStyleField = "";
			this.resIdField = 0;
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000ABE5 File Offset: 0x00008DE5
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x0000ABED File Offset: 0x00008DED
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

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000ABF6 File Offset: 0x00008DF6
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x0000ABFE File Offset: 0x00008DFE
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

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000AC07 File Offset: 0x00008E07
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0000AC0F File Offset: 0x00008E0F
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

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000AC18 File Offset: 0x00008E18
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0000AC20 File Offset: 0x00008E20
		[XmlElement(Order = 3)]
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

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000AC29 File Offset: 0x00008E29
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0000AC31 File Offset: 0x00008E31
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

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000AC3A File Offset: 0x00008E3A
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0000AC42 File Offset: 0x00008E42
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000AC4B File Offset: 0x00008E4B
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0000AC53 File Offset: 0x00008E53
		[DefaultValue("")]
		[XmlAttribute]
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

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0000AC5C File Offset: 0x00008E5C
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0000AC64 File Offset: 0x00008E64
		[DefaultValue(0)]
		[XmlAttribute]
		public int resId
		{
			get
			{
				return this.resIdField;
			}
			set
			{
				this.resIdField = value;
			}
		}

		// Token: 0x04000294 RID: 660
		private List<CT_Name> titleField;

		// Token: 0x04000295 RID: 661
		private List<CT_Description> descField;

		// Token: 0x04000296 RID: 662
		private List<CT_Category> catLstField;

		// Token: 0x04000297 RID: 663
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000298 RID: 664
		private string uniqueIdField;

		// Token: 0x04000299 RID: 665
		private string minVerField;

		// Token: 0x0400029A RID: 666
		private string defStyleField;

		// Token: 0x0400029B RID: 667
		private int resIdField;
	}
}
