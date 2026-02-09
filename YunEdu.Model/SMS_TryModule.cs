using System;

namespace YunEdu.Model
{
	// Token: 0x0200006E RID: 110
	[Serializable]
	public class SMS_TryModule
	{
		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x000087F3 File Offset: 0x000077F3
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x000087EA File Offset: 0x000077EA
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

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x00008804 File Offset: 0x00007804
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x000087FB File Offset: 0x000077FB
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

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x00008815 File Offset: 0x00007815
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x0000880C File Offset: 0x0000780C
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

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00008826 File Offset: 0x00007826
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x0000881D File Offset: 0x0000781D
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

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00008837 File Offset: 0x00007837
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x0000882E File Offset: 0x0000782E
		public Guid ModuleId
		{
			get
			{
				return this._moduleid;
			}
			set
			{
				this._moduleid = value;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x00008848 File Offset: 0x00007848
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x0000883F File Offset: 0x0000783F
		public int? TryTimes
		{
			get
			{
				return this._trytimes;
			}
			set
			{
				this._trytimes = value;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x00008859 File Offset: 0x00007859
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x00008850 File Offset: 0x00007850
		public int? TryUsedTimes
		{
			get
			{
				return this._tryusedtimes;
			}
			set
			{
				this._tryusedtimes = value;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x0000886A File Offset: 0x0000786A
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00008861 File Offset: 0x00007861
		public DateTime? TryStartTime
		{
			get
			{
				return this._trystarttime;
			}
			set
			{
				this._trystarttime = value;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x0000887B File Offset: 0x0000787B
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x00008872 File Offset: 0x00007872
		public DateTime? TryEndTime
		{
			get
			{
				return this._tryendtime;
			}
			set
			{
				this._tryendtime = value;
			}
		}

		// Token: 0x040005F6 RID: 1526
		private Guid _id;

		// Token: 0x040005F7 RID: 1527
		private int? _columnid;

		// Token: 0x040005F8 RID: 1528
		private string _columnpath;

		// Token: 0x040005F9 RID: 1529
		private Guid _userid;

		// Token: 0x040005FA RID: 1530
		private Guid _moduleid;

		// Token: 0x040005FB RID: 1531
		private int? _trytimes;

		// Token: 0x040005FC RID: 1532
		private int? _tryusedtimes;

		// Token: 0x040005FD RID: 1533
		private DateTime? _trystarttime;

		// Token: 0x040005FE RID: 1534
		private DateTime? _tryendtime;
	}
}
