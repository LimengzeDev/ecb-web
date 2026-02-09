using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x0200000C RID: 12
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_GroupShape
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00002840 File Offset: 0x00000A40
		public CT_GroupShape()
		{
			this.itemsField = new List<object>();
			this.grpSpPrField = new CT_GroupShapeProperties();
			this.nvGrpSpPrField = new CT_GroupShapeNonVisual();
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002869 File Offset: 0x00000A69
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002871 File Offset: 0x00000A71
		[XmlElement(Order = 0)]
		public CT_GroupShapeNonVisual nvGrpSpPr
		{
			get
			{
				return this.nvGrpSpPrField;
			}
			set
			{
				this.nvGrpSpPrField = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000287A File Offset: 0x00000A7A
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002882 File Offset: 0x00000A82
		[XmlElement(Order = 1)]
		public CT_GroupShapeProperties grpSpPr
		{
			get
			{
				return this.grpSpPrField;
			}
			set
			{
				this.grpSpPrField = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000288B File Offset: 0x00000A8B
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002893 File Offset: 0x00000A93
		[XmlElement("grpSp", typeof(CT_GroupShape), Order = 2)]
		[XmlElement("graphicFrame", typeof(CT_GraphicFrame), Order = 2)]
		[XmlElement("cxnSp", typeof(CT_Connector), Order = 2)]
		[XmlElement("pic", typeof(CT_Picture), Order = 2)]
		[XmlElement("sp", typeof(CT_Shape), Order = 2)]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x04000027 RID: 39
		private CT_GroupShapeNonVisual nvGrpSpPrField;

		// Token: 0x04000028 RID: 40
		private CT_GroupShapeProperties grpSpPrField;

		// Token: 0x04000029 RID: 41
		private List<object> itemsField;
	}
}
