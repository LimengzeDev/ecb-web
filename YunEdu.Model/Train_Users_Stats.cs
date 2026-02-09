using System;

namespace YunEdu.Model
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class Train_Users_Stats
	{
		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x00008CB9 File Offset: 0x00007CB9
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x00008CB0 File Offset: 0x00007CB0
		public Guid TrainUserStatId
		{
			get
			{
				return this._trainuserstatid;
			}
			set
			{
				this._trainuserstatid = value;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00008CCA File Offset: 0x00007CCA
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x00008CC1 File Offset: 0x00007CC1
		public string UserNo
		{
			get
			{
				return this._userno;
			}
			set
			{
				this._userno = value;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00008CDB File Offset: 0x00007CDB
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x00008CD2 File Offset: 0x00007CD2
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

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x00008CEC File Offset: 0x00007CEC
		// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x00008CE3 File Offset: 0x00007CE3
		public string AreaName
		{
			get
			{
				return this._areaname;
			}
			set
			{
				this._areaname = value;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x00008CFD File Offset: 0x00007CFD
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x00008CF4 File Offset: 0x00007CF4
		public string TName
		{
			get
			{
				return this._tname;
			}
			set
			{
				this._tname = value;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x00008D0E File Offset: 0x00007D0E
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x00008D05 File Offset: 0x00007D05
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

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00008D1F File Offset: 0x00007D1F
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x00008D16 File Offset: 0x00007D16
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

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x00008D30 File Offset: 0x00007D30
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x00008D27 File Offset: 0x00007D27
		public int? StatNum1
		{
			get
			{
				return this._statnum1;
			}
			set
			{
				this._statnum1 = value;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x00008D41 File Offset: 0x00007D41
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x00008D38 File Offset: 0x00007D38
		public int? StatNum2
		{
			get
			{
				return this._statnum2;
			}
			set
			{
				this._statnum2 = value;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x00008D52 File Offset: 0x00007D52
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x00008D49 File Offset: 0x00007D49
		public int? StatNum3
		{
			get
			{
				return this._statnum3;
			}
			set
			{
				this._statnum3 = value;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x00008D63 File Offset: 0x00007D63
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x00008D5A File Offset: 0x00007D5A
		public int? StatNum4
		{
			get
			{
				return this._statnum4;
			}
			set
			{
				this._statnum4 = value;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00008D74 File Offset: 0x00007D74
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x00008D6B File Offset: 0x00007D6B
		public int? StatNum5
		{
			get
			{
				return this._statnum5;
			}
			set
			{
				this._statnum5 = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00008D85 File Offset: 0x00007D85
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x00008D7C File Offset: 0x00007D7C
		public int? StatNum6
		{
			get
			{
				return this._statnum6;
			}
			set
			{
				this._statnum6 = value;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00008D96 File Offset: 0x00007D96
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x00008D8D File Offset: 0x00007D8D
		public int? StatNum7
		{
			get
			{
				return this._statnum7;
			}
			set
			{
				this._statnum7 = value;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00008DA7 File Offset: 0x00007DA7
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x00008D9E File Offset: 0x00007D9E
		public int? StatNumSum
		{
			get
			{
				return this._statnumsum;
			}
			set
			{
				this._statnumsum = value;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00008DB8 File Offset: 0x00007DB8
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x00008DAF File Offset: 0x00007DAF
		public int? StatYear
		{
			get
			{
				return this._statyear;
			}
			set
			{
				this._statyear = value;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x00008DC9 File Offset: 0x00007DC9
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x00008DC0 File Offset: 0x00007DC0
		public DateTime? LastUpdateTime
		{
			get
			{
				return this._lastupdatetime;
			}
			set
			{
				this._lastupdatetime = value;
			}
		}

		// Token: 0x0400063C RID: 1596
		private Guid _trainuserstatid;

		// Token: 0x0400063D RID: 1597
		private string _userno;

		// Token: 0x0400063E RID: 1598
		private Guid _userid;

		// Token: 0x0400063F RID: 1599
		private string _areaname;

		// Token: 0x04000640 RID: 1600
		private string _tname;

		// Token: 0x04000641 RID: 1601
		private int? _columnid;

		// Token: 0x04000642 RID: 1602
		private string _columnpath;

		// Token: 0x04000643 RID: 1603
		private int? _statnum1;

		// Token: 0x04000644 RID: 1604
		private int? _statnum2;

		// Token: 0x04000645 RID: 1605
		private int? _statnum3;

		// Token: 0x04000646 RID: 1606
		private int? _statnum4;

		// Token: 0x04000647 RID: 1607
		private int? _statnum5;

		// Token: 0x04000648 RID: 1608
		private int? _statnum6;

		// Token: 0x04000649 RID: 1609
		private int? _statnum7;

		// Token: 0x0400064A RID: 1610
		private int? _statnumsum;

		// Token: 0x0400064B RID: 1611
		private int? _statyear;

		// Token: 0x0400064C RID: 1612
		private DateTime? _lastupdatetime;
	}
}
