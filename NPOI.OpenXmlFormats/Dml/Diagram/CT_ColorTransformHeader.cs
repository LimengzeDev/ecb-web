using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000043 RID: 67
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[XmlRoot("colorsDefHdr", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ColorTransformHeader
	{
		// Token: 0x060002EC RID: 748 RVA: 0x00009B88 File Offset: 0x00007D88
		public CT_ColorTransformHeader()
		{
			this.catLstField = new List<CT_CTCategory>();
			this.descField = new List<CT_CTDescription>();
			this.titleField = new List<CT_CTName>();
			this.minVerField = "http://schemas.openxmlformats.org/drawingml/2006/diagram";
			this.resIdField = 0;
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00009BC3 File Offset: 0x00007DC3
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00009BCB File Offset: 0x00007DCB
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

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00009BD4 File Offset: 0x00007DD4
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x00009BDC File Offset: 0x00007DDC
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

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00009BE5 File Offset: 0x00007DE5
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00009BED File Offset: 0x00007DED
		[XmlArray(Order = 2)]
		[XmlArrayItem("cat", IsNullable = false)]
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

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00009BF6 File Offset: 0x00007DF6
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00009BFE File Offset: 0x00007DFE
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

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00009C07 File Offset: 0x00007E07
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x00009C0F File Offset: 0x00007E0F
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

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00009C18 File Offset: 0x00007E18
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x00009C20 File Offset: 0x00007E20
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

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00009C29 File Offset: 0x00007E29
		// (set) Token: 0x060002FA RID: 762 RVA: 0x00009C31 File Offset: 0x00007E31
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

		// Token: 0x0400014C RID: 332
		private List<CT_CTName> titleField;

		// Token: 0x0400014D RID: 333
		private List<CT_CTDescription> descField;

		// Token: 0x0400014E RID: 334
		private List<CT_CTCategory> catLstField;

		// Token: 0x0400014F RID: 335
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000150 RID: 336
		private string uniqueIdField;

		// Token: 0x04000151 RID: 337
		private string minVerField;

		// Token: 0x04000152 RID: 338
		private int resIdField;
	}
}
