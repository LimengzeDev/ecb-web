using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000109 RID: 265
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GvmlShape
	{
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00018331 File Offset: 0x00016531
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x00018339 File Offset: 0x00016539
		[XmlElement(Order = 0)]
		public CT_GvmlShapeNonVisual nvSpPr
		{
			get
			{
				return this.nvSpPrField;
			}
			set
			{
				this.nvSpPrField = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00018342 File Offset: 0x00016542
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x0001834A File Offset: 0x0001654A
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

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x00018353 File Offset: 0x00016553
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x0001835B File Offset: 0x0001655B
		[XmlElement(Order = 2)]
		public CT_GvmlTextShape txSp
		{
			get
			{
				return this.txSpField;
			}
			set
			{
				this.txSpField = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x00018364 File Offset: 0x00016564
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x0001836C File Offset: 0x0001656C
		[XmlElement(Order = 3)]
		public CT_ShapeStyle style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x00018375 File Offset: 0x00016575
		// (set) Token: 0x06000A00 RID: 2560 RVA: 0x0001837D File Offset: 0x0001657D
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

		// Token: 0x04000545 RID: 1349
		private CT_GvmlShapeNonVisual nvSpPrField;

		// Token: 0x04000546 RID: 1350
		private CT_ShapeProperties spPrField;

		// Token: 0x04000547 RID: 1351
		private CT_GvmlTextShape txSpField;

		// Token: 0x04000548 RID: 1352
		private CT_ShapeStyle styleField;

		// Token: 0x04000549 RID: 1353
		private CT_OfficeArtExtensionList extLstField;
	}
}
