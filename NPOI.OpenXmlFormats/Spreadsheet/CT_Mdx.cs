using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000544 RID: 1348
	public class CT_Mdx
	{
		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x0008584E File Offset: 0x00083A4E
		// (set) Token: 0x060035A6 RID: 13734 RVA: 0x00085856 File Offset: 0x00083A56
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

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x060035A7 RID: 13735 RVA: 0x0008585F File Offset: 0x00083A5F
		// (set) Token: 0x060035A8 RID: 13736 RVA: 0x00085867 File Offset: 0x00083A67
		public uint n
		{
			get
			{
				return this.nField;
			}
			set
			{
				this.nField = value;
			}
		}

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x060035A9 RID: 13737 RVA: 0x00085870 File Offset: 0x00083A70
		// (set) Token: 0x060035AA RID: 13738 RVA: 0x00085878 File Offset: 0x00083A78
		public ST_MdxFunctionType f
		{
			get
			{
				return this.fField;
			}
			set
			{
				this.fField = value;
			}
		}

		// Token: 0x040021F6 RID: 8694
		private object itemField;

		// Token: 0x040021F7 RID: 8695
		private uint nField;

		// Token: 0x040021F8 RID: 8696
		private ST_MdxFunctionType fField;
	}
}
