using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200010A RID: 266
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_GvmlConnectorNonVisual
	{
		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0001838E File Offset: 0x0001658E
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x00018396 File Offset: 0x00016596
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

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0001839F File Offset: 0x0001659F
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x000183A7 File Offset: 0x000165A7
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

		// Token: 0x0400054A RID: 1354
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x0400054B RID: 1355
		private CT_NonVisualConnectorProperties cNvCxnSpPrField;
	}
}
