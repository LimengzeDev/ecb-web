using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000004 RID: 4
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[Serializable]
	public class CT_Shape
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002518 File Offset: 0x00000718
		public CT_Shape()
		{
			this.txBodyField = new CT_TextBody();
			this.styleField = new CT_ShapeStyle();
			this.spPrField = new CT_ShapeProperties();
			this.nvSpPrField = new CT_ShapeNonVisual();
			this.fLocksTextField = true;
			this.fPublishedField = false;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002565 File Offset: 0x00000765
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000256D File Offset: 0x0000076D
		[XmlElement(Order = 0)]
		public CT_ShapeNonVisual nvSpPr
		{
			get
			{
				return this.nvSpPrField;
			}
			set
			{
				this.nvSpPrField = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002576 File Offset: 0x00000776
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000257E File Offset: 0x0000077E
		[XmlElement(Order = 1)]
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002587 File Offset: 0x00000787
		// (set) Token: 0x06000018 RID: 24 RVA: 0x0000258F File Offset: 0x0000078F
		[XmlElement(Order = 2)]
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000025A0 File Offset: 0x000007A0
		[XmlElement(Order = 3)]
		public CT_TextBody txBody
		{
			get
			{
				return this.txBodyField;
			}
			set
			{
				this.txBodyField = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000025A9 File Offset: 0x000007A9
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000025B1 File Offset: 0x000007B1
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000025BA File Offset: 0x000007BA
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000025C2 File Offset: 0x000007C2
		[XmlAttribute]
		public string textlink
		{
			get
			{
				return this.textlinkField;
			}
			set
			{
				this.textlinkField = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000025CB File Offset: 0x000007CB
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000025D3 File Offset: 0x000007D3
		[DefaultValue(true)]
		[XmlAttribute]
		public bool fLocksText
		{
			get
			{
				return this.fLocksTextField;
			}
			set
			{
				this.fLocksTextField = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000025DC File Offset: 0x000007DC
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000025E4 File Offset: 0x000007E4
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

		// Token: 0x04000007 RID: 7
		private CT_ShapeNonVisual nvSpPrField;

		// Token: 0x04000008 RID: 8
		private CT_ShapeProperties spPrField;

		// Token: 0x04000009 RID: 9
		private CT_ShapeStyle styleField;

		// Token: 0x0400000A RID: 10
		private CT_TextBody txBodyField;

		// Token: 0x0400000B RID: 11
		private string macroField;

		// Token: 0x0400000C RID: 12
		private string textlinkField;

		// Token: 0x0400000D RID: 13
		private bool fLocksTextField;

		// Token: 0x0400000E RID: 14
		private bool fPublishedField;
	}
}
