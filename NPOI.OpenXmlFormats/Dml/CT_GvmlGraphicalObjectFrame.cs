using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200010F RID: 271
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GvmlGraphicalObjectFrame
	{
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x000184B5 File Offset: 0x000166B5
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x000184BD File Offset: 0x000166BD
		[XmlElement(Order = 0)]
		public CT_GvmlGraphicFrameNonVisual nvGraphicFramePr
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

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x000184C6 File Offset: 0x000166C6
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x000184CE File Offset: 0x000166CE
		[XmlElement(Order = 1)]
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

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x000184D7 File Offset: 0x000166D7
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x000184DF File Offset: 0x000166DF
		[XmlElement(Order = 2)]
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

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x000184E8 File Offset: 0x000166E8
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x000184F0 File Offset: 0x000166F0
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

		// Token: 0x04000559 RID: 1369
		private CT_GvmlGraphicFrameNonVisual nvGraphicFramePrField;

		// Token: 0x0400055A RID: 1370
		private CT_GraphicalObject graphicField;

		// Token: 0x0400055B RID: 1371
		private CT_Transform2D xfrmField;

		// Token: 0x0400055C RID: 1372
		private CT_OfficeArtExtensionList extLstField;
	}
}
