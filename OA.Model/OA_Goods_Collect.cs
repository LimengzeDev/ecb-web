using System;

namespace OA.Model
{
	// Token: 0x02000029 RID: 41
	[Serializable]
	public class OA_Goods_Collect
	{
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00003D2C File Offset: 0x00001F2C
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00003D23 File Offset: 0x00001F23
		public int CollectID
		{
			get
			{
				return this._collectid;
			}
			set
			{
				this._collectid = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00003D3D File Offset: 0x00001F3D
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00003D34 File Offset: 0x00001F34
		public string CollectNo
		{
			get
			{
				return this._collectno;
			}
			set
			{
				this._collectno = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00003D4E File Offset: 0x00001F4E
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00003D45 File Offset: 0x00001F45
		public string CollectName
		{
			get
			{
				return this._collectname;
			}
			set
			{
				this._collectname = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00003D5F File Offset: 0x00001F5F
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00003D56 File Offset: 0x00001F56
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00003D70 File Offset: 0x00001F70
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00003D67 File Offset: 0x00001F67
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00003D81 File Offset: 0x00001F81
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00003D78 File Offset: 0x00001F78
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00003D92 File Offset: 0x00001F92
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00003D89 File Offset: 0x00001F89
		public DateTime? PlanTime
		{
			get
			{
				return this._plantime;
			}
			set
			{
				this._plantime = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00003DA3 File Offset: 0x00001FA3
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00003D9A File Offset: 0x00001F9A
		public int? DeptID
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00003DB4 File Offset: 0x00001FB4
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00003DAB File Offset: 0x00001FAB
		public string DeptName
		{
			get
			{
				return this._deptname;
			}
			set
			{
				this._deptname = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00003DC5 File Offset: 0x00001FC5
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00003DBC File Offset: 0x00001FBC
		public string CollectMarks
		{
			get
			{
				return this._collectmarks;
			}
			set
			{
				this._collectmarks = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00003DD6 File Offset: 0x00001FD6
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00003DCD File Offset: 0x00001FCD
		public int? TotalCount
		{
			get
			{
				return this._totalcount;
			}
			set
			{
				this._totalcount = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00003DE7 File Offset: 0x00001FE7
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00003DDE File Offset: 0x00001FDE
		public decimal? TotalPrice
		{
			get
			{
				return this._totalprice;
			}
			set
			{
				this._totalprice = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00003DF8 File Offset: 0x00001FF8
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00003DEF File Offset: 0x00001FEF
		public int? Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00003E09 File Offset: 0x00002009
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00003E00 File Offset: 0x00002000
		public bool IsCheck
		{
			get
			{
				return this._ischeck;
			}
			set
			{
				this._ischeck = value;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00003E1A File Offset: 0x0000201A
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00003E11 File Offset: 0x00002011
		public Guid CheckUser
		{
			get
			{
				return this._checkuser;
			}
			set
			{
				this._checkuser = value;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00003E2B File Offset: 0x0000202B
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00003E22 File Offset: 0x00002022
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00003E3C File Offset: 0x0000203C
		// (set) Token: 0x06000381 RID: 897 RVA: 0x00003E33 File Offset: 0x00002033
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00003E4D File Offset: 0x0000204D
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00003E44 File Offset: 0x00002044
		public bool IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00003E5E File Offset: 0x0000205E
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00003E55 File Offset: 0x00002055
		public int? AreaId
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00003E6F File Offset: 0x0000206F
		// (set) Token: 0x06000387 RID: 903 RVA: 0x00003E66 File Offset: 0x00002066
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x0400019D RID: 413
		private int _collectid;

		// Token: 0x0400019E RID: 414
		private string _collectno;

		// Token: 0x0400019F RID: 415
		private string _collectname;

		// Token: 0x040001A0 RID: 416
		private Guid _createuser;

		// Token: 0x040001A1 RID: 417
		private string _username;

		// Token: 0x040001A2 RID: 418
		private DateTime? _createtime;

		// Token: 0x040001A3 RID: 419
		private DateTime? _plantime;

		// Token: 0x040001A4 RID: 420
		private int? _deptid;

		// Token: 0x040001A5 RID: 421
		private string _deptname;

		// Token: 0x040001A6 RID: 422
		private string _collectmarks;

		// Token: 0x040001A7 RID: 423
		private int? _totalcount;

		// Token: 0x040001A8 RID: 424
		private decimal? _totalprice;

		// Token: 0x040001A9 RID: 425
		private int? _status;

		// Token: 0x040001AA RID: 426
		private bool _ischeck;

		// Token: 0x040001AB RID: 427
		private Guid _checkuser;

		// Token: 0x040001AC RID: 428
		private DateTime? _checktime;

		// Token: 0x040001AD RID: 429
		private string _remark;

		// Token: 0x040001AE RID: 430
		private bool _isover;

		// Token: 0x040001AF RID: 431
		private int? _areaid;

		// Token: 0x040001B0 RID: 432
		private string _areapath;
	}
}
