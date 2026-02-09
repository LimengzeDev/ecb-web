using System;

namespace OA.Model
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class OA_KYXM_Money
	{
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00005101 File Offset: 0x00003301
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000050F8 File Offset: 0x000032F8
		public int ID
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

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00005112 File Offset: 0x00003312
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00005109 File Offset: 0x00003309
		public int? ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00005123 File Offset: 0x00003323
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0000511A File Offset: 0x0000331A
		public decimal? AllOfMoney
		{
			get
			{
				return this._allofmoney;
			}
			set
			{
				this._allofmoney = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00005134 File Offset: 0x00003334
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0000512B File Offset: 0x0000332B
		public decimal? SpentOfMonty
		{
			get
			{
				return this._spentofmonty;
			}
			set
			{
				this._spentofmonty = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00005145 File Offset: 0x00003345
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0000513C File Offset: 0x0000333C
		public string About
		{
			get
			{
				return this._about;
			}
			set
			{
				this._about = value;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00005156 File Offset: 0x00003356
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0000514D File Offset: 0x0000334D
		public Guid UserOfBaoXiao
		{
			get
			{
				return this._userofbaoxiao;
			}
			set
			{
				this._userofbaoxiao = value;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00005167 File Offset: 0x00003367
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0000515E File Offset: 0x0000335E
		public Guid UserOfJingBan
		{
			get
			{
				return this._userofjingban;
			}
			set
			{
				this._userofjingban = value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00005178 File Offset: 0x00003378
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0000516F File Offset: 0x0000336F
		public int? Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00005189 File Offset: 0x00003389
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00005180 File Offset: 0x00003380
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0000519A File Offset: 0x0000339A
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x00005191 File Offset: 0x00003391
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x000051AB File Offset: 0x000033AB
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x000051A2 File Offset: 0x000033A2
		public Guid ProjectID
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x000051BC File Offset: 0x000033BC
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x000051B3 File Offset: 0x000033B3
		public DateTime? SpentTime
		{
			get
			{
				return this._spenttime;
			}
			set
			{
				this._spenttime = value;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000051CD File Offset: 0x000033CD
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x000051C4 File Offset: 0x000033C4
		public string UseOfMoney
		{
			get
			{
				return this._useofmoney;
			}
			set
			{
				this._useofmoney = value;
			}
		}

		// Token: 0x040002B6 RID: 694
		private int _id;

		// Token: 0x040002B7 RID: 695
		private int? _parentid;

		// Token: 0x040002B8 RID: 696
		private decimal? _allofmoney;

		// Token: 0x040002B9 RID: 697
		private decimal? _spentofmonty;

		// Token: 0x040002BA RID: 698
		private string _about;

		// Token: 0x040002BB RID: 699
		private Guid _userofbaoxiao;

		// Token: 0x040002BC RID: 700
		private Guid _userofjingban;

		// Token: 0x040002BD RID: 701
		private int? _depth;

		// Token: 0x040002BE RID: 702
		private string _path;

		// Token: 0x040002BF RID: 703
		private string _name;

		// Token: 0x040002C0 RID: 704
		private Guid _projectid;

		// Token: 0x040002C1 RID: 705
		private DateTime? _spenttime;

		// Token: 0x040002C2 RID: 706
		private string _useofmoney;
	}
}
