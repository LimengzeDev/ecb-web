using System;

namespace OA.Model
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class OA_Goods_Repair
	{
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00004040 File Offset: 0x00002240
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00004037 File Offset: 0x00002237
		public int RepairID
		{
			get
			{
				return this._repairid;
			}
			set
			{
				this._repairid = value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00004051 File Offset: 0x00002251
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00004048 File Offset: 0x00002248
		public string RepairNo
		{
			get
			{
				return this._repairno;
			}
			set
			{
				this._repairno = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00004062 File Offset: 0x00002262
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00004059 File Offset: 0x00002259
		public string RepairName
		{
			get
			{
				return this._repairname;
			}
			set
			{
				this._repairname = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00004073 File Offset: 0x00002273
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x0000406A File Offset: 0x0000226A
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

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00004084 File Offset: 0x00002284
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0000407B File Offset: 0x0000227B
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

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00004095 File Offset: 0x00002295
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x0000408C File Offset: 0x0000228C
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

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000040A6 File Offset: 0x000022A6
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0000409D File Offset: 0x0000229D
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

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060003CB RID: 971 RVA: 0x000040B7 File Offset: 0x000022B7
		// (set) Token: 0x060003CA RID: 970 RVA: 0x000040AE File Offset: 0x000022AE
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

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060003CD RID: 973 RVA: 0x000040C8 File Offset: 0x000022C8
		// (set) Token: 0x060003CC RID: 972 RVA: 0x000040BF File Offset: 0x000022BF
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

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060003CF RID: 975 RVA: 0x000040D9 File Offset: 0x000022D9
		// (set) Token: 0x060003CE RID: 974 RVA: 0x000040D0 File Offset: 0x000022D0
		public string RepairMarks
		{
			get
			{
				return this._repairmarks;
			}
			set
			{
				this._repairmarks = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x000040EA File Offset: 0x000022EA
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x000040E1 File Offset: 0x000022E1
		public int? RepairTypeID
		{
			get
			{
				return this._repairtypeid;
			}
			set
			{
				this._repairtypeid = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000040FB File Offset: 0x000022FB
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x000040F2 File Offset: 0x000022F2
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

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0000410C File Offset: 0x0000230C
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00004103 File Offset: 0x00002303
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

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000411D File Offset: 0x0000231D
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x00004114 File Offset: 0x00002314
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

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000412E File Offset: 0x0000232E
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x00004125 File Offset: 0x00002325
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

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000413F File Offset: 0x0000233F
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00004136 File Offset: 0x00002336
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

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00004150 File Offset: 0x00002350
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00004147 File Offset: 0x00002347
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

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00004161 File Offset: 0x00002361
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00004158 File Offset: 0x00002358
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

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00004172 File Offset: 0x00002372
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00004169 File Offset: 0x00002369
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

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00004183 File Offset: 0x00002383
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x0000417A File Offset: 0x0000237A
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

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00004194 File Offset: 0x00002394
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000418B File Offset: 0x0000238B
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

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x000041A5 File Offset: 0x000023A5
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0000419C File Offset: 0x0000239C
		public string MaintenanceName
		{
			get
			{
				return this._maintenancename;
			}
			set
			{
				this._maintenancename = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000041B6 File Offset: 0x000023B6
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x000041AD File Offset: 0x000023AD
		public string MaintenancePhone
		{
			get
			{
				return this._maintenancephone;
			}
			set
			{
				this._maintenancephone = value;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000041BE File Offset: 0x000023BE
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000041C6 File Offset: 0x000023C6
		public string Place
		{
			get
			{
				return this._place;
			}
			set
			{
				this._place = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000041CF File Offset: 0x000023CF
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x000041D7 File Offset: 0x000023D7
		public Guid MaintenanceUserId
		{
			get
			{
				return this._maintenanceUserId;
			}
			set
			{
				this._maintenanceUserId = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x000041E0 File Offset: 0x000023E0
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x000041E8 File Offset: 0x000023E8
		public bool MaintenanceResult
		{
			get
			{
				return this._maintenanceResult;
			}
			set
			{
				this._maintenanceResult = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000041F1 File Offset: 0x000023F1
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x000041F9 File Offset: 0x000023F9
		public string MaintenanceDesc
		{
			get
			{
				return this._maintenanceDesc;
			}
			set
			{
				this._maintenanceDesc = value;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00004202 File Offset: 0x00002402
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0000420A File Offset: 0x0000240A
		public string CreatorPhone
		{
			get
			{
				return this._creatorPhone;
			}
			set
			{
				this._creatorPhone = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00004213 File Offset: 0x00002413
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0000421B File Offset: 0x0000241B
		public bool IsMaintenance
		{
			get
			{
				return this._isMaintenance;
			}
			set
			{
				this._isMaintenance = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00004224 File Offset: 0x00002424
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0000422C File Offset: 0x0000242C
		public DateTime? MaintenanceDate
		{
			get
			{
				return this._maintenanceDate;
			}
			set
			{
				this._maintenanceDate = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00004235 File Offset: 0x00002435
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0000423D File Offset: 0x0000243D
		public string RepairImg
		{
			get
			{
				return this._repairImg;
			}
			set
			{
				this._repairImg = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00004246 File Offset: 0x00002446
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x0000424E File Offset: 0x0000244E
		public DateTime? ConfirmMaintenanceTime
		{
			get
			{
				return this._confirmMaintenanceTime;
			}
			set
			{
				this._confirmMaintenanceTime = value;
			}
		}

		// Token: 0x040001C9 RID: 457
		private int _repairid;

		// Token: 0x040001CA RID: 458
		private string _repairno;

		// Token: 0x040001CB RID: 459
		private string _repairname;

		// Token: 0x040001CC RID: 460
		private Guid _createuser;

		// Token: 0x040001CD RID: 461
		private string _username;

		// Token: 0x040001CE RID: 462
		private DateTime? _createtime;

		// Token: 0x040001CF RID: 463
		private DateTime? _plantime;

		// Token: 0x040001D0 RID: 464
		private int? _deptid;

		// Token: 0x040001D1 RID: 465
		private string _deptname;

		// Token: 0x040001D2 RID: 466
		private string _repairmarks;

		// Token: 0x040001D3 RID: 467
		private int? _repairtypeid;

		// Token: 0x040001D4 RID: 468
		private int? _totalcount;

		// Token: 0x040001D5 RID: 469
		private decimal? _totalprice;

		// Token: 0x040001D6 RID: 470
		private int? _status;

		// Token: 0x040001D7 RID: 471
		private bool _ischeck;

		// Token: 0x040001D8 RID: 472
		private Guid _checkuser;

		// Token: 0x040001D9 RID: 473
		private DateTime? _checktime;

		// Token: 0x040001DA RID: 474
		private string _remark;

		// Token: 0x040001DB RID: 475
		private bool _isover;

		// Token: 0x040001DC RID: 476
		private int? _areaid;

		// Token: 0x040001DD RID: 477
		private string _areapath;

		// Token: 0x040001DE RID: 478
		private string _maintenancename;

		// Token: 0x040001DF RID: 479
		private string _maintenancephone;

		// Token: 0x040001E0 RID: 480
		private string _place;

		// Token: 0x040001E1 RID: 481
		private Guid _maintenanceUserId;

		// Token: 0x040001E2 RID: 482
		private bool _maintenanceResult;

		// Token: 0x040001E3 RID: 483
		private string _maintenanceDesc;

		// Token: 0x040001E4 RID: 484
		private string _creatorPhone;

		// Token: 0x040001E5 RID: 485
		private bool _isMaintenance;

		// Token: 0x040001E6 RID: 486
		private DateTime? _maintenanceDate;

		// Token: 0x040001E7 RID: 487
		private string _repairImg;

		// Token: 0x040001E8 RID: 488
		private DateTime? _confirmMaintenanceTime;
	}
}
