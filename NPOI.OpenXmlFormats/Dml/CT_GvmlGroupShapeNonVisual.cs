using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000110 RID: 272
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GvmlGroupShapeNonVisual
	{
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00018501 File Offset: 0x00016701
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x00018509 File Offset: 0x00016709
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

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00018512 File Offset: 0x00016712
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x0001851A File Offset: 0x0001671A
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

		// Token: 0x0400055D RID: 1373
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x0400055E RID: 1374
		private CT_NonVisualGroupDrawingShapeProps cNvGrpSpPrField;
	}
}
