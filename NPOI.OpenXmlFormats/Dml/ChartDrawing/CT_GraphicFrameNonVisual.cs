using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000009 RID: 9
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[Serializable]
	public class CT_GraphicFrameNonVisual
	{
		// Token: 0x06000045 RID: 69 RVA: 0x0000275C File Offset: 0x0000095C
		public CT_GraphicFrameNonVisual()
		{
			this.cNvGraphicFramePrField = new CT_NonVisualGraphicFrameProperties();
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000276F File Offset: 0x0000096F
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002777 File Offset: 0x00000977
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002780 File Offset: 0x00000980
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002788 File Offset: 0x00000988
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

		// Token: 0x0400001E RID: 30
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x0400001F RID: 31
		private CT_NonVisualGraphicFrameProperties cNvGraphicFramePrField;
	}
}
