using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200010C RID: 268
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GvmlPictureNonVisual
	{
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00018404 File Offset: 0x00016604
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x0001840C File Offset: 0x0001660C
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

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00018415 File Offset: 0x00016615
		// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0001841D File Offset: 0x0001661D
		[XmlElement(Order = 1)]
		public CT_NonVisualPictureProperties cNvPicPr
		{
			get
			{
				return this.cNvPicPrField;
			}
			set
			{
				this.cNvPicPrField = value;
			}
		}

		// Token: 0x04000550 RID: 1360
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000551 RID: 1361
		private CT_NonVisualPictureProperties cNvPicPrField;
	}
}
