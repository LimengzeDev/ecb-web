using System;

namespace OA.Model
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class OA_LiuCheng
	{
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00005525 File Offset: 0x00003725
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x0000551C File Offset: 0x0000371C
		public int LiuChengID
		{
			get
			{
				return this._liuchengid;
			}
			set
			{
				this._liuchengid = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00005536 File Offset: 0x00003736
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0000552D File Offset: 0x0000372D
		public string LiuChengName
		{
			get
			{
				return this._liuchengname;
			}
			set
			{
				this._liuchengname = value;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00005547 File Offset: 0x00003747
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0000553E File Offset: 0x0000373E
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00005558 File Offset: 0x00003758
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0000554F File Offset: 0x0000374F
		public int? SortID
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x00005569 File Offset: 0x00003769
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00005560 File Offset: 0x00003760
		public bool IsRequired
		{
			get
			{
				return this._isrequired;
			}
			set
			{
				this._isrequired = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0000557A File Offset: 0x0000377A
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x00005571 File Offset: 0x00003771
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0000558B File Offset: 0x0000378B
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x00005582 File Offset: 0x00003782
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

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0000559C File Offset: 0x0000379C
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00005593 File Offset: 0x00003793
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x000055AD File Offset: 0x000037AD
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x000055A4 File Offset: 0x000037A4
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

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x000055BE File Offset: 0x000037BE
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x000055B5 File Offset: 0x000037B5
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x000055CF File Offset: 0x000037CF
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x000055C6 File Offset: 0x000037C6
		public int? LiuChengType
		{
			get
			{
				return this._liuchengtype;
			}
			set
			{
				this._liuchengtype = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x000055E0 File Offset: 0x000037E0
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x000055D7 File Offset: 0x000037D7
		public bool IsOverNode
		{
			get
			{
				return this._isovernode;
			}
			set
			{
				this._isovernode = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x000055F1 File Offset: 0x000037F1
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x000055E8 File Offset: 0x000037E8
		public string CheckUsers
		{
			get
			{
				return this._checkusers;
			}
			set
			{
				this._checkusers = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00005602 File Offset: 0x00003802
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x000055F9 File Offset: 0x000037F9
		public string UserNames
		{
			get
			{
				return this._usernames;
			}
			set
			{
				this._usernames = value;
			}
		}

		// Token: 0x040002F2 RID: 754
		private int _liuchengid;

		// Token: 0x040002F3 RID: 755
		private string _liuchengname;

		// Token: 0x040002F4 RID: 756
		private int? _parentid;

		// Token: 0x040002F5 RID: 757
		private int? _sortid;

		// Token: 0x040002F6 RID: 758
		private bool _isrequired;

		// Token: 0x040002F7 RID: 759
		private bool _isdelete;

		// Token: 0x040002F8 RID: 760
		private Guid _createuser;

		// Token: 0x040002F9 RID: 761
		private DateTime? _createtime;

		// Token: 0x040002FA RID: 762
		private int? _areaid;

		// Token: 0x040002FB RID: 763
		private string _areapath;

		// Token: 0x040002FC RID: 764
		private int? _liuchengtype;

		// Token: 0x040002FD RID: 765
		private bool _isovernode;

		// Token: 0x040002FE RID: 766
		private string _checkusers;

		// Token: 0x040002FF RID: 767
		private string _usernames;
	}
}
