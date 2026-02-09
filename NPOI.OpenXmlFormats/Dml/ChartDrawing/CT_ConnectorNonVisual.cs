using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000005 RID: 5
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[Serializable]
	public class CT_ConnectorNonVisual
	{
		// Token: 0x06000023 RID: 35 RVA: 0x000025ED File Offset: 0x000007ED
		public CT_ConnectorNonVisual()
		{
			this.cNvCxnSpPrField = new CT_NonVisualConnectorProperties();
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002600 File Offset: 0x00000800
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002608 File Offset: 0x00000808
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002611 File Offset: 0x00000811
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002619 File Offset: 0x00000819
		[XmlElement(Order = 1)]
		public CT_NonVisualConnectorProperties cNvCxnSpPr
		{
			get
			{
				return this.cNvCxnSpPrField;
			}
			set
			{
				this.cNvCxnSpPrField = value;
			}
		}

		// Token: 0x0400000F RID: 15
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000010 RID: 16
		private CT_NonVisualConnectorProperties cNvCxnSpPrField;
	}
}
