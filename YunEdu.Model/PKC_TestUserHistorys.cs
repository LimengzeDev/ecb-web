using System;

namespace YunEdu.Model
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public class PKC_TestUserHistorys
	{
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00007E03 File Offset: 0x00006E03
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x00007DFA File Offset: 0x00006DFA
		public Guid TestUserId
		{
			get
			{
				return this._testuserid;
			}
			set
			{
				this._testuserid = value;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00007E14 File Offset: 0x00006E14
		// (set) Token: 0x06000B08 RID: 2824 RVA: 0x00007E0B File Offset: 0x00006E0B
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

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00007E25 File Offset: 0x00006E25
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x00007E1C File Offset: 0x00006E1C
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

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x00007E36 File Offset: 0x00006E36
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x00007E2D File Offset: 0x00006E2D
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

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00007E47 File Offset: 0x00006E47
		// (set) Token: 0x06000B0E RID: 2830 RVA: 0x00007E3E File Offset: 0x00006E3E
		public string FromIp
		{
			get
			{
				return this._fromip;
			}
			set
			{
				this._fromip = value;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x00007E58 File Offset: 0x00006E58
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x00007E4F File Offset: 0x00006E4F
		public decimal? AbilityValue
		{
			get
			{
				return this._abilityvalue;
			}
			set
			{
				this._abilityvalue = value;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x00007E69 File Offset: 0x00006E69
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x00007E60 File Offset: 0x00006E60
		public decimal? InformationValue
		{
			get
			{
				return this._informationvalue;
			}
			set
			{
				this._informationvalue = value;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x00007E7A File Offset: 0x00006E7A
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x00007E71 File Offset: 0x00006E71
		public bool IsEnd
		{
			get
			{
				return this._isend;
			}
			set
			{
				this._isend = value;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x00007E8B File Offset: 0x00006E8B
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x00007E82 File Offset: 0x00006E82
		public bool IsStart
		{
			get
			{
				return this._isstart;
			}
			set
			{
				this._isstart = value;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00007E9C File Offset: 0x00006E9C
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x00007E93 File Offset: 0x00006E93
		public DateTime? StartTime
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

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00007EAD File Offset: 0x00006EAD
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x00007EA4 File Offset: 0x00006EA4
		public DateTime? EndTime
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

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00007EBE File Offset: 0x00006EBE
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00007EB5 File Offset: 0x00006EB5
		public DateTime? LeftTimes
		{
			get
			{
				return this._lefttimes;
			}
			set
			{
				this._lefttimes = value;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00007ECF File Offset: 0x00006ECF
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00007EC6 File Offset: 0x00006EC6
		public bool IsView
		{
			get
			{
				return this._isview;
			}
			set
			{
				this._isview = value;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00007EE0 File Offset: 0x00006EE0
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00007ED7 File Offset: 0x00006ED7
		public DateTime? IsViewDate
		{
			get
			{
				return this._isviewdate;
			}
			set
			{
				this._isviewdate = value;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00007EF1 File Offset: 0x00006EF1
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00007EE8 File Offset: 0x00006EE8
		public bool IsCheat
		{
			get
			{
				return this._ischeat;
			}
			set
			{
				this._ischeat = value;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00007F02 File Offset: 0x00006F02
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x00007EF9 File Offset: 0x00006EF9
		public int? SeatNumber
		{
			get
			{
				return this._seatnumber;
			}
			set
			{
				this._seatnumber = value;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00007F13 File Offset: 0x00006F13
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x00007F0A File Offset: 0x00006F0A
		public Guid RoomId
		{
			get
			{
				return this._roomid;
			}
			set
			{
				this._roomid = value;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00007F24 File Offset: 0x00006F24
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x00007F1B File Offset: 0x00006F1B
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

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00007F35 File Offset: 0x00006F35
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00007F2C File Offset: 0x00006F2C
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

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00007F46 File Offset: 0x00006F46
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00007F3D File Offset: 0x00006F3D
		public string TicketNumber
		{
			get
			{
				return this._ticketnumber;
			}
			set
			{
				this._ticketnumber = value;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00007F57 File Offset: 0x00006F57
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x00007F4E File Offset: 0x00006F4E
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

		// Token: 0x04000566 RID: 1382
		private Guid _testuserid;

		// Token: 0x04000567 RID: 1383
		private Guid _testid;

		// Token: 0x04000568 RID: 1384
		private Guid _userid;

		// Token: 0x04000569 RID: 1385
		private bool _isenabled;

		// Token: 0x0400056A RID: 1386
		private string _fromip;

		// Token: 0x0400056B RID: 1387
		private decimal? _abilityvalue;

		// Token: 0x0400056C RID: 1388
		private decimal? _informationvalue;

		// Token: 0x0400056D RID: 1389
		private bool _isend;

		// Token: 0x0400056E RID: 1390
		private bool _isstart;

		// Token: 0x0400056F RID: 1391
		private DateTime? _starttime;

		// Token: 0x04000570 RID: 1392
		private DateTime? _endtime;

		// Token: 0x04000571 RID: 1393
		private DateTime? _lefttimes;

		// Token: 0x04000572 RID: 1394
		private bool _isview;

		// Token: 0x04000573 RID: 1395
		private DateTime? _isviewdate;

		// Token: 0x04000574 RID: 1396
		private bool _ischeat;

		// Token: 0x04000575 RID: 1397
		private int? _seatnumber;

		// Token: 0x04000576 RID: 1398
		private Guid _roomid;

		// Token: 0x04000577 RID: 1399
		private Guid _baomingid;

		// Token: 0x04000578 RID: 1400
		private DateTime? _createtime;

		// Token: 0x04000579 RID: 1401
		private string _ticketnumber;

		// Token: 0x0400057A RID: 1402
		private string _schoolyear;
	}
}
