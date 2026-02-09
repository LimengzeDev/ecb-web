using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000108 RID: 264
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GvmlShapeNonVisual
	{
		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00018307 File Offset: 0x00016507
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x0001830F File Offset: 0x0001650F
		[XmlElement(Order = 0)]
		public CT_NonVisualDrawingProps cNvPr
		{
			get
			{
				return this.cNvPrField;
			}
			set
			{
				this.cNvPrField = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x00018318 File Offset: 0x00016518
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x00018320 File Offset: 0x00016520
		[XmlElement(Order = 1)]
		public CT_NonVisualDrawingShapeProps cNvSpPr
		{
			get
			{
				return this.cNvSpPrField;
			}
			set
			{
				this.cNvSpPrField = value;
			}
		}

		// Token: 0x04000543 RID: 1347
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000544 RID: 1348
		private CT_NonVisualDrawingShapeProps cNvSpPrField;
	}
}
