using System;

namespace KCAP.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class kcap_rooms
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000023EC File Offset: 0x000005EC
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000023DF File Offset: 0x000005DF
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002410 File Offset: 0x00000610
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002404 File Offset: 0x00000604
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002434 File Offset: 0x00000634
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002428 File Offset: 0x00000628
		public string Columnpath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002458 File Offset: 0x00000658
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000244C File Offset: 0x0000064C
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002470 File Offset: 0x00000670
		public int Sort
		{
			get
			{
				return this._sort;
			}
			set
			{
				this._sort = value;
			}
		}

		// Token: 0x04000019 RID: 25
		private Guid _id;

		// Token: 0x0400001A RID: 26
		private int? _columnid;

		// Token: 0x0400001B RID: 27
		private string _columnpath;

		// Token: 0x0400001C RID: 28
		private string _name;

		// Token: 0x0400001D RID: 29
		private int _sort;
	}
}
