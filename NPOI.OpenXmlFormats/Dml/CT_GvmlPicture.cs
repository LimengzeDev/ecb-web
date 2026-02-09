using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200010D RID: 269
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GvmlPicture
	{
		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0001842E File Offset: 0x0001662E
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x00018436 File Offset: 0x00016636
		[XmlElement(Order = 0)]
		public CT_GvmlPictureNonVisual nvPicPr
		{
			get
			{
				return this.nvPicPrField;
			}
			set
			{
				this.nvPicPrField = value;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0001843F File Offset: 0x0001663F
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x00018447 File Offset: 0x00016647
		[XmlElement(Order = 1)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00018450 File Offset: 0x00016650
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x00018458 File Offset: 0x00016658
		[XmlElement(Order = 2)]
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

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00018461 File Offset: 0x00016661
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x00018469 File Offset: 0x00016669
		[XmlElement(Order = 3)]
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

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00018472 File Offset: 0x00016672
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0001847A File Offset: 0x0001667A
		[XmlElement(Order = 4)]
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

		// Token: 0x04000552 RID: 1362
		private CT_GvmlPictureNonVisual nvPicPrField;

		// Token: 0x04000553 RID: 1363
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04000554 RID: 1364
		private CT_ShapeProperties spPrField;

		// Token: 0x04000555 RID: 1365
		private CT_ShapeStyle styleField;

		// Token: 0x04000556 RID: 1366
		private CT_OfficeArtExtensionList extLstField;
	}
}
