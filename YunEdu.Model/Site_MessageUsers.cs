using System;

namespace YunEdu.Model
{
	// Token: 0x02000069 RID: 105
	[Serializable]
	public class Site_MessageUsers
	{
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00008468 File Offset: 0x00007468
		// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x0000845F File Offset: 0x0000745F
		public int MessageUserId
		{
			get
			{
				return this._messageuserid;
			}
			set
			{
				this._messageuserid = value;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00008479 File Offset: 0x00007479
		// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x00008470 File Offset: 0x00007470
		public Guid ToUserId
		{
			get
			{
				return this._touserid;
			}
			set
			{
				this._touserid = value;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0000848A File Offset: 0x0000748A
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x00008481 File Offset: 0x00007481
		public Guid MessageId
		{
			get
			{
				return this._messageid;
			}
			set
			{
				this._messageid = value;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x0000849B File Offset: 0x0000749B
		// (set) Token: 0x06000BCD RID: 3021 RVA: 0x00008492 File Offset: 0x00007492
		public bool IsReaded
		{
			get
			{
				return this._isreaded;
			}
			set
			{
				this._isreaded = value;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x000084AC File Offset: 0x000074AC
		// (set) Token: 0x06000BCF RID: 3023 RVA: 0x000084A3 File Offset: 0x000074A3
		public DateTime? LastReadTime
		{
			get
			{
				return this._lastreadtime;
			}
			set
			{
				this._lastreadtime = value;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x000084BD File Offset: 0x000074BD
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x000084B4 File Offset: 0x000074B4
		public bool IsFinished
		{
			get
			{
				return this._isfinished;
			}
			set
			{
				this._isfinished = value;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x000084CE File Offset: 0x000074CE
		// (set) Token: 0x06000BD3 RID: 3027 RVA: 0x000084C5 File Offset: 0x000074C5
		public DateTime? FinishedTime
		{
			get
			{
				return this._finishedtime;
			}
			set
			{
				this._finishedtime = value;
			}
		}

		// Token: 0x040005C3 RID: 1475
		private int _messageuserid;

		// Token: 0x040005C4 RID: 1476
		private Guid _touserid;

		// Token: 0x040005C5 RID: 1477
		private Guid _messageid;

		// Token: 0x040005C6 RID: 1478
		private bool _isreaded;

		// Token: 0x040005C7 RID: 1479
		private DateTime? _lastreadtime;

		// Token: 0x040005C8 RID: 1480
		private bool _isfinished;

		// Token: 0x040005C9 RID: 1481
		private DateTime? _finishedtime;
	}
}
