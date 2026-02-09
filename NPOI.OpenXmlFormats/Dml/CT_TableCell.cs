using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000126 RID: 294
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TableCell
	{
		// Token: 0x06000B16 RID: 2838 RVA: 0x00019A13 File Offset: 0x00017C13
		public CT_TableCell()
		{
			this.rowSpanField = 1;
			this.gridSpanField = 1;
			this.hMergeField = false;
			this.vMergeField = false;
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x00019A37 File Offset: 0x00017C37
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x00019A3F File Offset: 0x00017C3F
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

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00019A48 File Offset: 0x00017C48
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x00019A50 File Offset: 0x00017C50
		[XmlElement(Order = 1)]
		public CT_TableCellProperties tcPr
		{
			get
			{
				return this.tcPrField;
			}
			set
			{
				this.tcPrField = value;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00019A59 File Offset: 0x00017C59
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00019A61 File Offset: 0x00017C61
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

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00019A6A File Offset: 0x00017C6A
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00019A72 File Offset: 0x00017C72
		[XmlAttribute]
		[DefaultValue(1)]
		public int rowSpan
		{
			get
			{
				return this.rowSpanField;
			}
			set
			{
				this.rowSpanField = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00019A7B File Offset: 0x00017C7B
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00019A83 File Offset: 0x00017C83
		[DefaultValue(1)]
		[XmlAttribute]
		public int gridSpan
		{
			get
			{
				return this.gridSpanField;
			}
			set
			{
				this.gridSpanField = value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00019A8C File Offset: 0x00017C8C
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00019A94 File Offset: 0x00017C94
		[XmlAttribute]
		[DefaultValue(false)]
		public bool hMerge
		{
			get
			{
				return this.hMergeField;
			}
			set
			{
				this.hMergeField = value;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00019A9D File Offset: 0x00017C9D
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x00019AA5 File Offset: 0x00017CA5
		[DefaultValue(false)]
		[XmlAttribute]
		public bool vMerge
		{
			get
			{
				return this.vMergeField;
			}
			set
			{
				this.vMergeField = value;
			}
		}

		// Token: 0x040005B2 RID: 1458
		private CT_TextBody txBodyField;

		// Token: 0x040005B3 RID: 1459
		private CT_TableCellProperties tcPrField;

		// Token: 0x040005B4 RID: 1460
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040005B5 RID: 1461
		private int rowSpanField;

		// Token: 0x040005B6 RID: 1462
		private int gridSpanField;

		// Token: 0x040005B7 RID: 1463
		private bool hMergeField;

		// Token: 0x040005B8 RID: 1464
		private bool vMergeField;
	}
}
