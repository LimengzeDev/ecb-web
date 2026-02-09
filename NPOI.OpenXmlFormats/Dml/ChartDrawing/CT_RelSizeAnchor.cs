using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x0200000E RID: 14
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_RelSizeAnchor
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000028C6 File Offset: 0x00000AC6
		public CT_RelSizeAnchor()
		{
			this.toField = new CT_Marker();
			this.fromField = new CT_Marker();
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000028E4 File Offset: 0x00000AE4
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000028EC File Offset: 0x00000AEC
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000028F5 File Offset: 0x00000AF5
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000028FD File Offset: 0x00000AFD
		[XmlElement(Order = 1)]
		public CT_Marker to
		{
			get
			{
				return this.toField;
			}
			set
			{
				this.toField = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002906 File Offset: 0x00000B06
		// (set) Token: 0x0600006C RID: 108 RVA: 0x0000290E File Offset: 0x00000B0E
		[XmlElement("sp", typeof(CT_Shape), Order = 2)]
		[XmlElement("grpSp", typeof(CT_GroupShape), Order = 2)]
		[XmlElement("pic", typeof(CT_Picture), Order = 2)]
		[XmlElement("cxnSp", typeof(CT_Connector), Order = 2)]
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

		// Token: 0x0400002C RID: 44
		private CT_Marker fromField;

		// Token: 0x0400002D RID: 45
		private CT_Marker toField;

		// Token: 0x0400002E RID: 46
		private object itemField;
	}
}
