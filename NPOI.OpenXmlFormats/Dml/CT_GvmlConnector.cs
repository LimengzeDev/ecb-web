using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200010B RID: 267
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GvmlConnector
	{
		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x000183B8 File Offset: 0x000165B8
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x000183C0 File Offset: 0x000165C0
		[XmlElement(Order = 0)]
		public CT_GvmlConnectorNonVisual nvCxnSpPr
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x000183C9 File Offset: 0x000165C9
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x000183D1 File Offset: 0x000165D1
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

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000183DA File Offset: 0x000165DA
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x000183E2 File Offset: 0x000165E2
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

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x000183EB File Offset: 0x000165EB
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x000183F3 File Offset: 0x000165F3
		[XmlElement(Order = 3)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x0400054C RID: 1356
		private CT_GvmlConnectorNonVisual nvCxnSpPrField;

		// Token: 0x0400054D RID: 1357
		private CT_ShapeProperties spPrField;

		// Token: 0x0400054E RID: 1358
		private CT_ShapeStyle styleField;

		// Token: 0x0400054F RID: 1359
		private CT_OfficeArtExtensionList extLstField;
	}
}
