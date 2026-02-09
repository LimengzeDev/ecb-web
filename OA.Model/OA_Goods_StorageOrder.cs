using System;

namespace OA.Model
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public class OA_Goods_StorageOrder
	{
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00004491 File Offset: 0x00002691
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00004488 File Offset: 0x00002688
		public int StorageOrderID
		{
			get
			{
				return this._storageorderid;
			}
			set
			{
				this._storageorderid = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x000044A2 File Offset: 0x000026A2
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00004499 File Offset: 0x00002699
		public string StorOrderNo
		{
			get
			{
				return this._stororderno;
			}
			set
			{
				this._stororderno = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x000044B3 File Offset: 0x000026B3
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x000044AA File Offset: 0x000026AA
		public string StorOrderName
		{
			get
			{
				return this._storordername;
			}
			set
			{
				this._storordername = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x000044C4 File Offset: 0x000026C4
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x000044BB File Offset: 0x000026BB
		public int? StorageType
		{
			get
			{
				return this._storagetype;
			}
			set
			{
				this._storagetype = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000044D5 File Offset: 0x000026D5
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x000044CC File Offset: 0x000026CC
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

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000044E6 File Offset: 0x000026E6
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000044DD File Offset: 0x000026DD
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

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000044F7 File Offset: 0x000026F7
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x000044EE File Offset: 0x000026EE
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

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00004508 File Offset: 0x00002708
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x000044FF File Offset: 0x000026FF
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

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00004519 File Offset: 0x00002719
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00004510 File Offset: 0x00002710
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

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000452A File Offset: 0x0000272A
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00004521 File Offset: 0x00002721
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

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000453B File Offset: 0x0000273B
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00004532 File Offset: 0x00002732
		public string StorOrderMarks
		{
			get
			{
				return this._storordermarks;
			}
			set
			{
				this._storordermarks = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0000454C File Offset: 0x0000274C
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x00004543 File Offset: 0x00002743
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

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0000455D File Offset: 0x0000275D
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00004554 File Offset: 0x00002754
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

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0000456E File Offset: 0x0000276E
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00004565 File Offset: 0x00002765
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

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0000457F File Offset: 0x0000277F
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00004576 File Offset: 0x00002776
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

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00004590 File Offset: 0x00002790
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00004587 File Offset: 0x00002787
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

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x000045A1 File Offset: 0x000027A1
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00004598 File Offset: 0x00002798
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

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x000045B2 File Offset: 0x000027B2
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x000045A9 File Offset: 0x000027A9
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

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x000045C3 File Offset: 0x000027C3
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x000045BA File Offset: 0x000027BA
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

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000045D4 File Offset: 0x000027D4
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x000045CB File Offset: 0x000027CB
		public int? FromApplyID
		{
			get
			{
				return this._fromapplyid;
			}
			set
			{
				this._fromapplyid = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x000045E5 File Offset: 0x000027E5
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x000045DC File Offset: 0x000027DC
		public int? FromCollectID
		{
			get
			{
				return this._fromcollectid;
			}
			set
			{
				this._fromcollectid = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x000045F6 File Offset: 0x000027F6
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x000045ED File Offset: 0x000027ED
		public int? FromRepairID
		{
			get
			{
				return this._fromrepairid;
			}
			set
			{
				this._fromrepairid = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00004607 File Offset: 0x00002807
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x000045FE File Offset: 0x000027FE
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

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00004618 File Offset: 0x00002818
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0000460F File Offset: 0x0000280F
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

		// Token: 0x04000206 RID: 518
		private int _storageorderid;

		// Token: 0x04000207 RID: 519
		private string _stororderno;

		// Token: 0x04000208 RID: 520
		private string _storordername;

		// Token: 0x04000209 RID: 521
		private int? _storagetype;

		// Token: 0x0400020A RID: 522
		private Guid _createuser;

		// Token: 0x0400020B RID: 523
		private string _username;

		// Token: 0x0400020C RID: 524
		private DateTime? _createtime;

		// Token: 0x0400020D RID: 525
		private DateTime? _plantime;

		// Token: 0x0400020E RID: 526
		private int? _deptid;

		// Token: 0x0400020F RID: 527
		private string _deptname;

		// Token: 0x04000210 RID: 528
		private string _storordermarks;

		// Token: 0x04000211 RID: 529
		private int? _totalcount;

		// Token: 0x04000212 RID: 530
		private decimal? _totalprice;

		// Token: 0x04000213 RID: 531
		private int? _status;

		// Token: 0x04000214 RID: 532
		private bool _ischeck;

		// Token: 0x04000215 RID: 533
		private Guid _checkuser;

		// Token: 0x04000216 RID: 534
		private DateTime? _checktime;

		// Token: 0x04000217 RID: 535
		private string _remark;

		// Token: 0x04000218 RID: 536
		private bool _isover;

		// Token: 0x04000219 RID: 537
		private int? _fromapplyid = new int?(0);

		// Token: 0x0400021A RID: 538
		private int? _fromcollectid = new int?(0);

		// Token: 0x0400021B RID: 539
		private int? _fromrepairid = new int?(0);

		// Token: 0x0400021C RID: 540
		private int? _areaid;

		// Token: 0x0400021D RID: 541
		private string _areapath;
	}
}
