using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000107 RID: 263
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GvmlTextShape
	{
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000182CC File Offset: 0x000164CC
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x000182D4 File Offset: 0x000164D4
		[XmlElement(Order = 0)]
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

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x000182DD File Offset: 0x000164DD
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x000182E5 File Offset: 0x000164E5
		[XmlElement("xfrm", typeof(CT_Transform2D), Order = 1)]
		[XmlElement("useSpRect", typeof(CT_GvmlUseShapeRectangle), Order = 1)]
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

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x000182EE File Offset: 0x000164EE
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x000182F6 File Offset: 0x000164F6
		[XmlElement(Order = 2)]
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

		// Token: 0x04000540 RID: 1344
		private CT_TextBody txBodyField;

		// Token: 0x04000541 RID: 1345
		private object itemField;

		// Token: 0x04000542 RID: 1346
		private CT_OfficeArtExtensionList extLstField;
	}
}
