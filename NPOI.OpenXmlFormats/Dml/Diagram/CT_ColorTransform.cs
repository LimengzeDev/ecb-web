using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200003B RID: 59
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot("colorsDef", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ColorTransform
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x000098EC File Offset: 0x00007AEC
		public CT_ColorTransform()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.styleLblField = new List<CT_CTStyleLabel>();
			this.catLstField = new List<CT_CTCategory>();
			this.descField = new List<CT_CTDescription>();
			this.titleField = new List<CT_CTName>();
			this.uniqueIdField = "";
			this.minVerField = "http://schemas.openxmlformats.org/drawingml/2006/diagram";
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000994C File Offset: 0x00007B4C
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00009954 File Offset: 0x00007B54
		[XmlElement("title", Order = 0)]
		public List<CT_CTName> title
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000995D File Offset: 0x00007B5D
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00009965 File Offset: 0x00007B65
		[XmlElement("desc", Order = 1)]
		public List<CT_CTDescription> desc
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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000996E File Offset: 0x00007B6E
		// (set) Token: 0x060002BC RID: 700 RVA: 0x00009976 File Offset: 0x00007B76
		[XmlArrayItem("cat", IsNullable = false)]
		[XmlArray(Order = 2)]
		public List<CT_CTCategory> catLst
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

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000997F File Offset: 0x00007B7F
		// (set) Token: 0x060002BE RID: 702 RVA: 0x00009987 File Offset: 0x00007B87
		[XmlElement("styleLbl", Order = 3)]
		public List<CT_CTStyleLabel> styleLbl
		{
			get
			{
				return this.styleLblField;
			}
			set
			{
				this.styleLblField = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00009990 File Offset: 0x00007B90
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x00009998 File Offset: 0x00007B98
		[XmlElement(Order = 4)]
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

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x000099A1 File Offset: 0x00007BA1
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x000099A9 File Offset: 0x00007BA9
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

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x000099B2 File Offset: 0x00007BB2
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x000099BA File Offset: 0x00007BBA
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

		// Token: 0x0400012D RID: 301
		private List<CT_CTName> titleField;

		// Token: 0x0400012E RID: 302
		private List<CT_CTDescription> descField;

		// Token: 0x0400012F RID: 303
		private List<CT_CTCategory> catLstField;

		// Token: 0x04000130 RID: 304
		private List<CT_CTStyleLabel> styleLblField;

		// Token: 0x04000131 RID: 305
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000132 RID: 306
		private string uniqueIdField;

		// Token: 0x04000133 RID: 307
		private string minVerField;
	}
}
