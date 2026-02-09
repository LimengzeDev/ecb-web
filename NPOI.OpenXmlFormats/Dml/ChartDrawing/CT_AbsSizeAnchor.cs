using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x0200000F RID: 15
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_AbsSizeAnchor
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00002917 File Offset: 0x00000B17
		public CT_AbsSizeAnchor()
		{
			this.fromField = new CT_Marker();
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600006E RID: 110 RVA: 0x0000292A File Offset: 0x00000B2A
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002932 File Offset: 0x00000B32
		[XmlElement(Order = 0)]
		public CT_Marker from
		{
			get
			{
				return this.fromField;
			}
			set
			{
				this.fromField = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000293B File Offset: 0x00000B3B
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002943 File Offset: 0x00000B43
		[XmlElement(Order = 1)]
		public CT_PositiveSize2D ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000294C File Offset: 0x00000B4C
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002954 File Offset: 0x00000B54
		[XmlElement("grpSp", typeof(CT_GroupShape), Order = 2)]
		[XmlElement("cxnSp", typeof(CT_Connector), Order = 2)]
		[XmlElement("pic", typeof(CT_Picture), Order = 2)]
		[XmlElement("sp", typeof(CT_Shape), Order = 2)]
		[XmlElement("graphicFrame", typeof(CT_GraphicFrame), Order = 2)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x0400002F RID: 47
		private CT_Marker fromField;

		// Token: 0x04000030 RID: 48
		private CT_PositiveSize2D extField;

		// Token: 0x04000031 RID: 49
		private object itemField;
	}
}
