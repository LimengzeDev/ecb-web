using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000008 RID: 8
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Picture
	{
		// Token: 0x06000038 RID: 56 RVA: 0x000026C6 File Offset: 0x000008C6
		public CT_Picture()
		{
			this.blipFillField = new CT_BlipFillProperties();
			this.nvPicPrField = new CT_PictureNonVisual();
			this.macroField = "";
			this.fPublishedField = false;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000026F6 File Offset: 0x000008F6
		// (set) Token: 0x0600003A RID: 58 RVA: 0x000026FE File Offset: 0x000008FE
		[XmlElement(Order = 0)]
		public CT_PictureNonVisual nvPicPr
		{
			get
			{
				return this.nvPicPrField;
			}
			set
			{
				this.nvPicPrField = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002707 File Offset: 0x00000907
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000270F File Offset: 0x0000090F
		[XmlElement(Order = 1)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002720 File Offset: 0x00000920
		[XmlElement(Order = 2)]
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002729 File Offset: 0x00000929
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002731 File Offset: 0x00000931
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000273A File Offset: 0x0000093A
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002742 File Offset: 0x00000942
		[XmlAttribute]
		[DefaultValue("")]
		public string macro
		{
			get
			{
				return this.macroField;
			}
			set
			{
				this.macroField = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000274B File Offset: 0x0000094B
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002753 File Offset: 0x00000953
		[XmlAttribute]
		[DefaultValue(false)]
		public bool fPublished
		{
			get
			{
				return this.fPublishedField;
			}
			set
			{
				this.fPublishedField = value;
			}
		}

		// Token: 0x04000018 RID: 24
		private CT_PictureNonVisual nvPicPrField;

		// Token: 0x04000019 RID: 25
		private CT_BlipFillProperties blipFillField;

		// Token: 0x0400001A RID: 26
		private CT_ShapeProperties spPrField;

		// Token: 0x0400001B RID: 27
		private CT_ShapeStyle styleField;

		// Token: 0x0400001C RID: 28
		private string macroField;

		// Token: 0x0400001D RID: 29
		private bool fPublishedField;
	}
}
