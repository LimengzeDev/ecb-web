using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x0200000B RID: 11
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GroupShapeNonVisual
	{
		// Token: 0x06000055 RID: 85 RVA: 0x0000280B File Offset: 0x00000A0B
		public CT_GroupShapeNonVisual()
		{
			this.cNvGrpSpPrField = new CT_NonVisualGroupDrawingShapeProps();
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000281E File Offset: 0x00000A1E
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002826 File Offset: 0x00000A26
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000282F File Offset: 0x00000A2F
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002837 File Offset: 0x00000A37
		[XmlElement(Order = 1)]
		public CT_NonVisualGroupDrawingShapeProps cNvGrpSpPr
		{
			get
			{
				return this.cNvGrpSpPrField;
			}
			set
			{
				this.cNvGrpSpPrField = value;
			}
		}

		// Token: 0x04000025 RID: 37
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000026 RID: 38
		private CT_NonVisualGroupDrawingShapeProps cNvGrpSpPrField;
	}
}
