using System;

namespace WJDC.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class WJDC_RangeUnits
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002404 File Offset: 0x00000604
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000023F7 File Offset: 0x000005F7
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002428 File Offset: 0x00000628
		// (set) Token: 0x06000038 RID: 56 RVA: 0x0000241C File Offset: 0x0000061C
		public Guid SuerveryId
		{
			get
			{
				return this._suerveryid;
			}
			set
			{
				this._suerveryid = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000244C File Offset: 0x0000064C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002440 File Offset: 0x00000640
		public int? RangeColumnId
		{
			get
			{
				return this._rangecolumnid;
			}
			set
			{
				this._rangecolumnid = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002470 File Offset: 0x00000670
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002464 File Offset: 0x00000664
		public string RangeColumnPath
		{
			get
			{
				return this._rangecolumnpath;
			}
			set
			{
				this._rangecolumnpath = value;
			}
		}

		// Token: 0x0400001A RID: 26
		private Guid _id;

		// Token: 0x0400001B RID: 27
		private Guid _suerveryid;

		// Token: 0x0400001C RID: 28
		private int? _rangecolumnid;

		// Token: 0x0400001D RID: 29
		private string _rangecolumnpath;
	}
}
