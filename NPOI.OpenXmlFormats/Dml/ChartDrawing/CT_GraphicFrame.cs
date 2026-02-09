using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x0200000A RID: 10
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GraphicFrame
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00002791 File Offset: 0x00000991
		public CT_GraphicFrame()
		{
			this.graphicField = new CT_GraphicalObject();
			this.nvGraphicFramePrField = new CT_GraphicFrameNonVisual();
			this.fPublishedField = false;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000027B6 File Offset: 0x000009B6
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000027BE File Offset: 0x000009BE
		[XmlElement(Order = 0)]
		public CT_GraphicFrameNonVisual nvGraphicFramePr
		{
			get
			{
				return this.nvGraphicFramePrField;
			}
			set
			{
				this.nvGraphicFramePrField = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000027C7 File Offset: 0x000009C7
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000027CF File Offset: 0x000009CF
		[XmlElement(Order = 1)]
		public CT_Transform2D xfrm
		{
			get
			{
				return this.xfrmField;
			}
			set
			{
				this.xfrmField = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000027D8 File Offset: 0x000009D8
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000027E0 File Offset: 0x000009E0
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 2)]
		public CT_GraphicalObject graphic
		{
			get
			{
				return this.graphicField;
			}
			set
			{
				this.graphicField = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000027E9 File Offset: 0x000009E9
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000027F1 File Offset: 0x000009F1
		[XmlAttribute]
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000027FA File Offset: 0x000009FA
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002802 File Offset: 0x00000A02
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x04000020 RID: 32
		private CT_GraphicFrameNonVisual nvGraphicFramePrField;

		// Token: 0x04000021 RID: 33
		private CT_Transform2D xfrmField;

		// Token: 0x04000022 RID: 34
		private CT_GraphicalObject graphicField;

		// Token: 0x04000023 RID: 35
		private string macroField;

		// Token: 0x04000024 RID: 36
		private bool fPublishedField;
	}
}
