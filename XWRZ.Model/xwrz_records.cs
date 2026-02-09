using System;

namespace XWRZ.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class xwrz_records
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000022ED File Offset: 0x000004ED
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000022E4 File Offset: 0x000004E4
		public int Id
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000022FE File Offset: 0x000004FE
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000022F5 File Offset: 0x000004F5
		public int ColumnId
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000230F File Offset: 0x0000050F
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002306 File Offset: 0x00000506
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002317 File Offset: 0x00000517
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002331 File Offset: 0x00000531
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002328 File Offset: 0x00000528
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002342 File Offset: 0x00000542
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002339 File Offset: 0x00000539
		public int ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002353 File Offset: 0x00000553
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000234A File Offset: 0x0000054A
		public int Week
		{
			get
			{
				return this._week;
			}
			set
			{
				this._week = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000235B File Offset: 0x0000055B
		public int Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002375 File Offset: 0x00000575
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0000236C File Offset: 0x0000056C
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002386 File Offset: 0x00000586
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000237D File Offset: 0x0000057D
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002397 File Offset: 0x00000597
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000238E File Offset: 0x0000058E
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000023A8 File Offset: 0x000005A8
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000239F File Offset: 0x0000059F
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x04000025 RID: 37
		private int _id;

		// Token: 0x04000026 RID: 38
		private int _columnid;

		// Token: 0x04000027 RID: 39
		private string _columnpath;

		// Token: 0x04000028 RID: 40
		private Guid _gradeid;

		// Token: 0x04000029 RID: 41
		private Guid _classid;

		// Token: 0x0400002A RID: 42
		private int _itemid;

		// Token: 0x0400002B RID: 43
		private int _week;

		// Token: 0x0400002C RID: 44
		private int _score;

		// Token: 0x0400002D RID: 45
		private string _description;

		// Token: 0x0400002E RID: 46
		private string _title;

		// Token: 0x0400002F RID: 47
		private Guid _userid;

		// Token: 0x04000030 RID: 48
		private DateTime? _createtime;
	}
}
