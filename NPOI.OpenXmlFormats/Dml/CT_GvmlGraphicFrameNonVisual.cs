using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200010E RID: 270
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GvmlGraphicFrameNonVisual
	{
		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x0001848B File Offset: 0x0001668B
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x00018493 File Offset: 0x00016693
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

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x0001849C File Offset: 0x0001669C
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x000184A4 File Offset: 0x000166A4
		[XmlElement(Order = 1)]
		public CT_NonVisualGraphicFrameProperties cNvGraphicFramePr
		{
			get
			{
				return this.cNvGraphicFramePrField;
			}
			set
			{
				this.cNvGraphicFramePrField = value;
			}
		}

		// Token: 0x04000557 RID: 1367
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000558 RID: 1368
		private CT_NonVisualGraphicFrameProperties cNvGraphicFramePrField;
	}
}
