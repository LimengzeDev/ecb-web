using System;

namespace OA.Model
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class OA_KYXM_Project
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x000051E6 File Offset: 0x000033E6
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x000051DD File Offset: 0x000033DD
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

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x000051F7 File Offset: 0x000033F7
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x000051EE File Offset: 0x000033EE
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

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00005208 File Offset: 0x00003408
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x000051FF File Offset: 0x000033FF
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

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00005219 File Offset: 0x00003419
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x00005210 File Offset: 0x00003410
		public string ProjectName
		{
			get
			{
				return this._projectname;
			}
			set
			{
				this._projectname = value;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0000522A File Offset: 0x0000342A
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x00005221 File Offset: 0x00003421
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

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0000523B File Offset: 0x0000343B
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x00005232 File Offset: 0x00003432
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

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0000524C File Offset: 0x0000344C
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x00005243 File Offset: 0x00003443
		public Guid MasterUser
		{
			get
			{
				return this._masteruser;
			}
			set
			{
				this._masteruser = value;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0000525D File Offset: 0x0000345D
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x00005254 File Offset: 0x00003454
		public Guid TbMemberId
		{
			get
			{
				return this._tbmemberid;
			}
			set
			{
				this._tbmemberid = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0000526E File Offset: 0x0000346E
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x00005265 File Offset: 0x00003465
		public string ProjectProgress
		{
			get
			{
				return this._projectprogress;
			}
			set
			{
				this._projectprogress = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0000527F File Offset: 0x0000347F
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x00005276 File Offset: 0x00003476
		public int? ProjectState
		{
			get
			{
				return this._projectstate;
			}
			set
			{
				this._projectstate = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00005290 File Offset: 0x00003490
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x00005287 File Offset: 0x00003487
		public string ReMark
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

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x000052A1 File Offset: 0x000034A1
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00005298 File Offset: 0x00003498
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x000052B2 File Offset: 0x000034B2
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x000052A9 File Offset: 0x000034A9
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

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x000052C3 File Offset: 0x000034C3
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x000052BA File Offset: 0x000034BA
		public Guid MoneyId
		{
			get
			{
				return this._moneyid;
			}
			set
			{
				this._moneyid = value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x000052D4 File Offset: 0x000034D4
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x000052CB File Offset: 0x000034CB
		public bool ProjectType
		{
			get
			{
				return this._projecttype;
			}
			set
			{
				this._projecttype = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x000052E5 File Offset: 0x000034E5
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x000052DC File Offset: 0x000034DC
		public string ComeFrom
		{
			get
			{
				return this._comefrom;
			}
			set
			{
				this._comefrom = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x000052F6 File Offset: 0x000034F6
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x000052ED File Offset: 0x000034ED
		public string WenHao
		{
			get
			{
				return this._wenhao;
			}
			set
			{
				this._wenhao = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00005307 File Offset: 0x00003507
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x000052FE File Offset: 0x000034FE
		public string NameJia
		{
			get
			{
				return this._namejia;
			}
			set
			{
				this._namejia = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00005318 File Offset: 0x00003518
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0000530F File Offset: 0x0000350F
		public string HeTongNum
		{
			get
			{
				return this._hetongnum;
			}
			set
			{
				this._hetongnum = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00005329 File Offset: 0x00003529
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x00005320 File Offset: 0x00003520
		public decimal? HeTongMoney
		{
			get
			{
				return this._hetongmoney;
			}
			set
			{
				this._hetongmoney = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0000533A File Offset: 0x0000353A
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00005331 File Offset: 0x00003531
		public string YaoQiu
		{
			get
			{
				return this._yaoqiu;
			}
			set
			{
				this._yaoqiu = value;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0000534B File Offset: 0x0000354B
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x00005342 File Offset: 0x00003542
		public int? MoneyState
		{
			get
			{
				return this._moneystate;
			}
			set
			{
				this._moneystate = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0000535C File Offset: 0x0000355C
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x00005353 File Offset: 0x00003553
		public decimal? MoneyAll
		{
			get
			{
				return this._moneyall;
			}
			set
			{
				this._moneyall = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000536D File Offset: 0x0000356D
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00005364 File Offset: 0x00003564
		public decimal? MoneySpent
		{
			get
			{
				return this._moneyspent;
			}
			set
			{
				this._moneyspent = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0000537E File Offset: 0x0000357E
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00005375 File Offset: 0x00003575
		public Guid ScienceMaster
		{
			get
			{
				return this._sciencemaster;
			}
			set
			{
				this._sciencemaster = value;
			}
		}

		// Token: 0x040002C3 RID: 707
		private Guid _id;

		// Token: 0x040002C4 RID: 708
		private int? _columnid;

		// Token: 0x040002C5 RID: 709
		private string _columnpath;

		// Token: 0x040002C6 RID: 710
		private string _projectname;

		// Token: 0x040002C7 RID: 711
		private DateTime? _starttime;

		// Token: 0x040002C8 RID: 712
		private DateTime? _endtime;

		// Token: 0x040002C9 RID: 713
		private Guid _masteruser;

		// Token: 0x040002CA RID: 714
		private Guid _tbmemberid;

		// Token: 0x040002CB RID: 715
		private string _projectprogress;

		// Token: 0x040002CC RID: 716
		private int? _projectstate;

		// Token: 0x040002CD RID: 717
		private string _remark;

		// Token: 0x040002CE RID: 718
		private Guid _creator;

		// Token: 0x040002CF RID: 719
		private DateTime? _createtime;

		// Token: 0x040002D0 RID: 720
		private Guid _moneyid;

		// Token: 0x040002D1 RID: 721
		private bool _projecttype;

		// Token: 0x040002D2 RID: 722
		private string _comefrom;

		// Token: 0x040002D3 RID: 723
		private string _wenhao;

		// Token: 0x040002D4 RID: 724
		private string _namejia;

		// Token: 0x040002D5 RID: 725
		private string _hetongnum;

		// Token: 0x040002D6 RID: 726
		private decimal? _hetongmoney;

		// Token: 0x040002D7 RID: 727
		private string _yaoqiu;

		// Token: 0x040002D8 RID: 728
		private int? _moneystate;

		// Token: 0x040002D9 RID: 729
		private decimal? _moneyall;

		// Token: 0x040002DA RID: 730
		private decimal? _moneyspent;

		// Token: 0x040002DB RID: 731
		private Guid _sciencemaster;
	}
}
