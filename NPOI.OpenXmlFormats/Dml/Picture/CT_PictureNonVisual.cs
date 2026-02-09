using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Picture
{
	// Token: 0x0200011A RID: 282
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/picture")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PictureNonVisual
	{
		// Token: 0x06000A79 RID: 2681 RVA: 0x0001889C File Offset: 0x00016A9C
		public CT_NonVisualDrawingProps AddNewCNvPr()
		{
			this.cNvPrField = new CT_NonVisualDrawingProps();
			return this.cNvPrField;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x000188AF File Offset: 0x00016AAF
		public CT_NonVisualPictureProperties AddNewCNvPicPr()
		{
			this.cNvPicPrField = new CT_NonVisualPictureProperties();
			return this.cNvPicPrField;
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x000188C2 File Offset: 0x00016AC2
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x000188CA File Offset: 0x00016ACA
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

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000188D3 File Offset: 0x00016AD3
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x000188DB File Offset: 0x00016ADB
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

		// Token: 0x06000A7F RID: 2687 RVA: 0x000188E4 File Offset: 0x00016AE4
		internal void Write(StreamWriter sw, string p)
		{
			sw.Write(string.Format("<{0}>", p));
			if (this.cNvPr != null)
			{
				this.cNvPr.Write(sw, "cNvPr");
			}
			if (this.cNvPicPr != null)
			{
				this.cNvPicPr.Write(sw, "cNvPicPr");
			}
			sw.Write(string.Format("</{0}>", p));
		}

		// Token: 0x0400057C RID: 1404
		private CT_NonVisualDrawingProps cNvPrField = new CT_NonVisualDrawingProps();

		// Token: 0x0400057D RID: 1405
		private CT_NonVisualPictureProperties cNvPicPrField = new CT_NonVisualPictureProperties();
	}
}
