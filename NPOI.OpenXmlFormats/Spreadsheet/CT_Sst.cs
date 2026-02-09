using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000266 RID: 614
	[XmlRoot(ElementName = "sst", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Sst
	{
		// Token: 0x06001A4C RID: 6732 RVA: 0x0003EF55 File Offset: 0x0003D155
		public CT_Sst()
		{
			this.siField = new List<CT_Rst>();
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x0003EF68 File Offset: 0x0003D168
		// (set) Token: 0x06001A4E RID: 6734 RVA: 0x0003EF70 File Offset: 0x0003D170
		[XmlElement]
		public List<CT_Rst> si
		{
			get
			{
				return this.siField;
			}
			set
			{
				this.siField = value;
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06001A4F RID: 6735 RVA: 0x0003EF79 File Offset: 0x0003D179
		// (set) Token: 0x06001A50 RID: 6736 RVA: 0x0003EF81 File Offset: 0x0003D181
		[XmlElement]
		public CT_ExtensionList extLst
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

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x0003EF8A File Offset: 0x0003D18A
		// (set) Token: 0x06001A52 RID: 6738 RVA: 0x0003EF92 File Offset: 0x0003D192
		[XmlAttribute]
		public int count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
				this.countFieldSpecified = true;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x0003EFA2 File Offset: 0x0003D1A2
		// (set) Token: 0x06001A54 RID: 6740 RVA: 0x0003EFAA File Offset: 0x0003D1AA
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x0003EFB3 File Offset: 0x0003D1B3
		// (set) Token: 0x06001A56 RID: 6742 RVA: 0x0003EFBB File Offset: 0x0003D1BB
		[XmlAttribute]
		public int uniqueCount
		{
			get
			{
				return this.uniqueCountField;
			}
			set
			{
				this.uniqueCountField = value;
				this.uniqueCountFieldSpecified = true;
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x0003EFCB File Offset: 0x0003D1CB
		// (set) Token: 0x06001A58 RID: 6744 RVA: 0x0003EFD3 File Offset: 0x0003D1D3
		public bool uniqueCountSpecified
		{
			get
			{
				return this.uniqueCountFieldSpecified;
			}
			set
			{
				this.uniqueCountFieldSpecified = value;
			}
		}

		// Token: 0x04000E08 RID: 3592
		private List<CT_Rst> siField;

		// Token: 0x04000E09 RID: 3593
		private CT_ExtensionList extLstField;

		// Token: 0x04000E0A RID: 3594
		private int countField;

		// Token: 0x04000E0B RID: 3595
		private bool countFieldSpecified;

		// Token: 0x04000E0C RID: 3596
		private int uniqueCountField;

		// Token: 0x04000E0D RID: 3597
		private bool uniqueCountFieldSpecified;
	}
}
