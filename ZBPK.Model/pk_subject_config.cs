using System;

namespace ZBPK.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class pk_subject_config
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000025F4 File Offset: 0x000007F4
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000025E9 File Offset: 0x000007E9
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002618 File Offset: 0x00000818
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000260C File Offset: 0x0000080C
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000263C File Offset: 0x0000083C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002630 File Offset: 0x00000830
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002660 File Offset: 0x00000860
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002654 File Offset: 0x00000854
		public Guid ConfigId
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002684 File Offset: 0x00000884
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002678 File Offset: 0x00000878
		public int? Num
		{
			get
			{
				return this._num;
			}
			set
			{
				this._num = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026A8 File Offset: 0x000008A8
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000269C File Offset: 0x0000089C
		public string Category
		{
			get
			{
				return this._category;
			}
			set
			{
				this._category = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026CC File Offset: 0x000008CC
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026C0 File Offset: 0x000008C0
		public TimeSpan? StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026F0 File Offset: 0x000008F0
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026E4 File Offset: 0x000008E4
		public TimeSpan? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x04000027 RID: 39
		private Guid _id;

		// Token: 0x04000028 RID: 40
		private int? _columnid;

		// Token: 0x04000029 RID: 41
		private string _columnpath;

		// Token: 0x0400002A RID: 42
		private Guid _configid;

		// Token: 0x0400002B RID: 43
		private int? _num;

		// Token: 0x0400002C RID: 44
		private string _category;

		// Token: 0x0400002D RID: 45
		private TimeSpan? _starttime;

		// Token: 0x0400002E RID: 46
		private TimeSpan? _endtime;
	}
}
