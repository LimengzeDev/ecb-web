using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000007 RID: 7
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PictureNonVisual
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00002691 File Offset: 0x00000891
		public CT_PictureNonVisual()
		{
			this.cNvPicPrField = new CT_NonVisualPictureProperties();
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000026A4 File Offset: 0x000008A4
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000026AC File Offset: 0x000008AC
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000026B5 File Offset: 0x000008B5
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000026BD File Offset: 0x000008BD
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

		// Token: 0x04000016 RID: 22
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000017 RID: 23
		private CT_NonVisualPictureProperties cNvPicPrField;
	}
}
