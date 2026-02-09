using System;

namespace ECB.PC.Model
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class ecb_reboot_config
	{
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00005488 File Offset: 0x00003688
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000547C File Offset: 0x0000367C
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

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600031B RID: 795 RVA: 0x000054AC File Offset: 0x000036AC
		// (set) Token: 0x0600031A RID: 794 RVA: 0x000054A0 File Offset: 0x000036A0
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

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600031D RID: 797 RVA: 0x000054D0 File Offset: 0x000036D0
		// (set) Token: 0x0600031C RID: 796 RVA: 0x000054C4 File Offset: 0x000036C4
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

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600031F RID: 799 RVA: 0x000054F4 File Offset: 0x000036F4
		// (set) Token: 0x0600031E RID: 798 RVA: 0x000054E8 File Offset: 0x000036E8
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

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00005518 File Offset: 0x00003718
		// (set) Token: 0x06000320 RID: 800 RVA: 0x0000550C File Offset: 0x0000370C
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

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000553C File Offset: 0x0000373C
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00005530 File Offset: 0x00003730
		public DateTime? BootTime
		{
			get
			{
				return this._boottime;
			}
			set
			{
				this._boottime = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00005560 File Offset: 0x00003760
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00005554 File Offset: 0x00003754
		public DateTime? OffTime
		{
			get
			{
				return this._offtime;
			}
			set
			{
				this._offtime = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00005584 File Offset: 0x00003784
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00005578 File Offset: 0x00003778
		public int WeekId
		{
			get
			{
				return this._weekid;
			}
			set
			{
				this._weekid = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000329 RID: 809 RVA: 0x000055A8 File Offset: 0x000037A8
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000559C File Offset: 0x0000379C
		public int IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600032B RID: 811 RVA: 0x000055CC File Offset: 0x000037CC
		// (set) Token: 0x0600032A RID: 810 RVA: 0x000055C0 File Offset: 0x000037C0
		public string SeriaNo
		{
			get
			{
				return this._seriano;
			}
			set
			{
				this._seriano = value;
			}
		}

		// Token: 0x0400017F RID: 383
		private Guid _id;

		// Token: 0x04000180 RID: 384
		private int? _columnid;

		// Token: 0x04000181 RID: 385
		private string _columnpath;

		// Token: 0x04000182 RID: 386
		private Guid _gradeid;

		// Token: 0x04000183 RID: 387
		private Guid _classid;

		// Token: 0x04000184 RID: 388
		private DateTime? _boottime;

		// Token: 0x04000185 RID: 389
		private DateTime? _offtime;

		// Token: 0x04000186 RID: 390
		private int _weekid;

		// Token: 0x04000187 RID: 391
		private int _isenable;

		// Token: 0x04000188 RID: 392
		private string _seriano;
	}
}
