using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000125 RID: 293
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TableRow
	{
		// Token: 0x06000B0F RID: 2831 RVA: 0x000199C2 File Offset: 0x00017BC2
		public CT_TableRow()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.tcField = new List<CT_TableCell>();
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x000199E0 File Offset: 0x00017BE0
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x000199E8 File Offset: 0x00017BE8
		[XmlElement("tc", Order = 0)]
		public List<CT_TableCell> tc
		{
			get
			{
				return this.tcField;
			}
			set
			{
				this.tcField = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x000199F1 File Offset: 0x00017BF1
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x000199F9 File Offset: 0x00017BF9
		[XmlElement(Order = 1)]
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

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00019A02 File Offset: 0x00017C02
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00019A0A File Offset: 0x00017C0A
		[XmlAttribute]
		public long h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x040005AF RID: 1455
		private List<CT_TableCell> tcField;

		// Token: 0x040005B0 RID: 1456
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040005B1 RID: 1457
		private long hField;
	}
}
