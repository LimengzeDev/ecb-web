using System;

namespace YunEdu.Model
{
	// Token: 0x02000061 RID: 97
	[Serializable]
	public class PKC_TestTeachers
	{
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00007D40 File Offset: 0x00006D40
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00007D37 File Offset: 0x00006D37
		public Guid TestTeacherId
		{
			get
			{
				return this._testteacherid;
			}
			set
			{
				this._testteacherid = value;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00007D51 File Offset: 0x00006D51
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00007D48 File Offset: 0x00006D48
		public Guid TestId
		{
			get
			{
				return this._testid;
			}
			set
			{
				this._testid = value;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00007D62 File Offset: 0x00006D62
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x00007D59 File Offset: 0x00006D59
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

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x00007D73 File Offset: 0x00006D73
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00007D6A File Offset: 0x00006D6A
		public int? JianKaoCount
		{
			get
			{
				return this._jiankaocount;
			}
			set
			{
				this._jiankaocount = value;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00007D84 File Offset: 0x00006D84
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x00007D7B File Offset: 0x00006D7B
		public Guid BaoMingId
		{
			get
			{
				return this._baomingid;
			}
			set
			{
				this._baomingid = value;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00007D95 File Offset: 0x00006D95
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x00007D8C File Offset: 0x00006D8C
		public bool IsEnabled
		{
			get
			{
				return this._isenabled;
			}
			set
			{
				this._isenabled = value;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00007DA6 File Offset: 0x00006DA6
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x00007D9D File Offset: 0x00006D9D
		public int? Position
		{
			get
			{
				return this._position;
			}
			set
			{
				this._position = value;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00007DB7 File Offset: 0x00006DB7
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x00007DAE File Offset: 0x00006DAE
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

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00007DC8 File Offset: 0x00006DC8
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00007DBF File Offset: 0x00006DBF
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

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00007DD9 File Offset: 0x00006DD9
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00007DD0 File Offset: 0x00006DD0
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

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00007DEA File Offset: 0x00006DEA
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x00007DE1 File Offset: 0x00006DE1
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x0400055B RID: 1371
		private Guid _testteacherid;

		// Token: 0x0400055C RID: 1372
		private Guid _testid;

		// Token: 0x0400055D RID: 1373
		private Guid _userid;

		// Token: 0x0400055E RID: 1374
		private int? _jiankaocount;

		// Token: 0x0400055F RID: 1375
		private Guid _baomingid;

		// Token: 0x04000560 RID: 1376
		private bool _isenabled;

		// Token: 0x04000561 RID: 1377
		private int? _position;

		// Token: 0x04000562 RID: 1378
		private DateTime? _createtime;

		// Token: 0x04000563 RID: 1379
		private int? _columnid;

		// Token: 0x04000564 RID: 1380
		private string _columnpath;

		// Token: 0x04000565 RID: 1381
		private string _schoolyear;
	}
}
