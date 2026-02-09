using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000006 RID: 6
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Connector
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002622 File Offset: 0x00000822
		public CT_Connector()
		{
			this.nvCxnSpPrField = new CT_ConnectorNonVisual();
			this.fPublishedField = false;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000029 RID: 41 RVA: 0x0000263C File Offset: 0x0000083C
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002644 File Offset: 0x00000844
		[XmlElement(Order = 0)]
		public CT_ConnectorNonVisual nvCxnSpPr
		{
			get
			{
				return this.nvCxnSpPrField;
			}
			set
			{
				this.nvCxnSpPrField = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000264D File Offset: 0x0000084D
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002655 File Offset: 0x00000855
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000265E File Offset: 0x0000085E
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002666 File Offset: 0x00000866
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0000266F File Offset: 0x0000086F
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002677 File Offset: 0x00000877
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002680 File Offset: 0x00000880
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002688 File Offset: 0x00000888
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

		// Token: 0x04000011 RID: 17
		private CT_ConnectorNonVisual nvCxnSpPrField;

		// Token: 0x04000012 RID: 18
		private CT_ShapeProperties spPrField;

		// Token: 0x04000013 RID: 19
		private CT_ShapeStyle styleField;

		// Token: 0x04000014 RID: 20
		private string macroField;

		// Token: 0x04000015 RID: 21
		private bool fPublishedField;
	}
}
