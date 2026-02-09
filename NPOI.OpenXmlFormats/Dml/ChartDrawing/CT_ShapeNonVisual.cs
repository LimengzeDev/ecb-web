using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000003 RID: 3
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_ShapeNonVisual
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000024D6 File Offset: 0x000006D6
		public CT_ShapeNonVisual()
		{
			this.cNvSpPrField = new CT_NonVisualDrawingShapeProps();
			this.cNvPrField = new CT_NonVisualDrawingProps();
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000024F4 File Offset: 0x000006F4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000024FC File Offset: 0x000006FC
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002505 File Offset: 0x00000705
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000250D File Offset: 0x0000070D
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

		// Token: 0x04000005 RID: 5
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000006 RID: 6
		private CT_NonVisualDrawingShapeProps cNvSpPrField;
	}
}
