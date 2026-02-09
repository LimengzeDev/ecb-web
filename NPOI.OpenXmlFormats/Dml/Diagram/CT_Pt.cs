using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000047 RID: 71
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Pt
	{
		// Token: 0x0600030C RID: 780 RVA: 0x00009D18 File Offset: 0x00007F18
		public CT_Pt()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.tField = new CT_TextBody();
			this.spPrField = new CT_ShapeProperties();
			this.prSetField = new CT_ElemPropSet();
			this.typeField = ST_PtType.node;
			this.cxnIdField = "0";
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00009D69 File Offset: 0x00007F69
		// (set) Token: 0x0600030E RID: 782 RVA: 0x00009D71 File Offset: 0x00007F71
		[XmlElement(Order = 0)]
		public CT_ElemPropSet prSet
		{
			get
			{
				return this.prSetField;
			}
			set
			{
				this.prSetField = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00009D7A File Offset: 0x00007F7A
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00009D82 File Offset: 0x00007F82
		[XmlElement(Order = 1)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00009D8B File Offset: 0x00007F8B
		// (set) Token: 0x06000312 RID: 786 RVA: 0x00009D93 File Offset: 0x00007F93
		[XmlElement(Order = 2)]
		public CT_TextBody t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00009D9C File Offset: 0x00007F9C
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00009DA4 File Offset: 0x00007FA4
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

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00009DAD File Offset: 0x00007FAD
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00009DB5 File Offset: 0x00007FB5
		[XmlAttribute]
		public string modelId
		{
			get
			{
				return this.modelIdField;
			}
			set
			{
				this.modelIdField = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00009DBE File Offset: 0x00007FBE
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00009DC6 File Offset: 0x00007FC6
		[XmlAttribute]
		[DefaultValue(ST_PtType.node)]
		public ST_PtType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00009DCF File Offset: 0x00007FCF
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00009DD7 File Offset: 0x00007FD7
		[DefaultValue("0")]
		[XmlAttribute]
		public string cxnId
		{
			get
			{
				return this.cxnIdField;
			}
			set
			{
				this.cxnIdField = value;
			}
		}

		// Token: 0x0400015A RID: 346
		private CT_ElemPropSet prSetField;

		// Token: 0x0400015B RID: 347
		private CT_ShapeProperties spPrField;

		// Token: 0x0400015C RID: 348
		private CT_TextBody tField;

		// Token: 0x0400015D RID: 349
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400015E RID: 350
		private string modelIdField;

		// Token: 0x0400015F RID: 351
		private ST_PtType typeField;

		// Token: 0x04000160 RID: 352
		private string cxnIdField;
	}
}
