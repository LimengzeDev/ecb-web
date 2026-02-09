using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000111 RID: 273
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GvmlGroupShape
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0001852B File Offset: 0x0001672B
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00018533 File Offset: 0x00016733
		[XmlElement(Order = 0)]
		public CT_GvmlGroupShapeNonVisual nvGrpSpPr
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

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0001853C File Offset: 0x0001673C
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00018544 File Offset: 0x00016744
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

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0001854D File Offset: 0x0001674D
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00018555 File Offset: 0x00016755
		[XmlElement("cxnSp", typeof(CT_GvmlConnector), Order = 2)]
		[XmlElement("pic", typeof(CT_GvmlPicture), Order = 2)]
		[XmlElement("sp", typeof(CT_GvmlShape), Order = 2)]
		[XmlElement("txSp", typeof(CT_GvmlTextShape), Order = 2)]
		[XmlElement("graphicFrame", typeof(CT_GvmlGraphicalObjectFrame), Order = 2)]
		[XmlElement("grpSp", typeof(CT_GvmlGroupShape), Order = 2)]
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

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0001855E File Offset: 0x0001675E
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00018566 File Offset: 0x00016766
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

		// Token: 0x0400055F RID: 1375
		private CT_GvmlGroupShapeNonVisual nvGrpSpPrField;

		// Token: 0x04000560 RID: 1376
		private CT_GroupShapeProperties grpSpPrField;

		// Token: 0x04000561 RID: 1377
		private List<object> itemsField;

		// Token: 0x04000562 RID: 1378
		private CT_OfficeArtExtensionList extLstField;
	}
}
