using System;

namespace ClassBrand.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class ecb_mode_config
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026D4 File Offset: 0x000008D4
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026C7 File Offset: 0x000008C7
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026F8 File Offset: 0x000008F8
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026EC File Offset: 0x000008EC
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000271C File Offset: 0x0000091C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002710 File Offset: 0x00000910
		public string ColumnPath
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002740 File Offset: 0x00000940
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002734 File Offset: 0x00000934
		public string Mode
		{
			get
			{
				return this._mode;
			}
			set
			{
				this._mode = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002758 File Offset: 0x00000958
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00002770 File Offset: 0x00000970
		public Guid ClassBrandId
		{
			get
			{
				return this._classbrandid;
			}
			set
			{
				this._classbrandid = value;
			}
		}

		// Token: 0x0400002D RID: 45
		private Guid _id;

		// Token: 0x0400002E RID: 46
		private int? _columnid;

		// Token: 0x0400002F RID: 47
		private string _columnpath;

		// Token: 0x04000030 RID: 48
		private string _mode;

		// Token: 0x04000031 RID: 49
		private Guid _classbrandid;
	}
}
