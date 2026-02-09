using System;

namespace YunEdu.Model
{
	// Token: 0x02000073 RID: 115
	public class Train_XueDuanColumns
	{
		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x00008DD9 File Offset: 0x00007DD9
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x00008DE1 File Offset: 0x00007DE1
		public int ColumnOrderId { get; set; }

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00008DEA File Offset: 0x00007DEA
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x00008DF2 File Offset: 0x00007DF2
		public int ListStyle { get; set; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x00008DFB File Offset: 0x00007DFB
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x00008E03 File Offset: 0x00007E03
		public int ColumnType { get; set; }

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00008E0C File Offset: 0x00007E0C
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x00008E14 File Offset: 0x00007E14
		public int SubColumnId { get; set; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x00008E1D File Offset: 0x00007E1D
		// (set) Token: 0x06000CEE RID: 3310 RVA: 0x00008E25 File Offset: 0x00007E25
		public Guid SubAppId { get; set; }

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x00008E2E File Offset: 0x00007E2E
		// (set) Token: 0x06000CF0 RID: 3312 RVA: 0x00008E36 File Offset: 0x00007E36
		public bool IsRelated { get; set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x00008E48 File Offset: 0x00007E48
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x00008E3F File Offset: 0x00007E3F
		public int ColumnID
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

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x00008E59 File Offset: 0x00007E59
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x00008E50 File Offset: 0x00007E50
		public string ColumnName
		{
			get
			{
				return this._columnname;
			}
			set
			{
				this._columnname = value;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x00008E6A File Offset: 0x00007E6A
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x00008E61 File Offset: 0x00007E61
		public int ParentID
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

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x00008E7B File Offset: 0x00007E7B
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x00008E72 File Offset: 0x00007E72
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

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x00008E8C File Offset: 0x00007E8C
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x00008E83 File Offset: 0x00007E83
		public int ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00008E9D File Offset: 0x00007E9D
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x00008E94 File Offset: 0x00007E94
		public int ColumnOrder
		{
			get
			{
				return this._columnorder;
			}
			set
			{
				this._columnorder = value;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00008EAE File Offset: 0x00007EAE
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x00008EA5 File Offset: 0x00007EA5
		public string ColumnIntro
		{
			get
			{
				return this._columnintro;
			}
			set
			{
				this._columnintro = value;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00008EBF File Offset: 0x00007EBF
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x00008EB6 File Offset: 0x00007EB6
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x00008ED0 File Offset: 0x00007ED0
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x00008EC7 File Offset: 0x00007EC7
		public string ColumnPic
		{
			get
			{
				return this._columnpic;
			}
			set
			{
				this._columnpic = value;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00008EE1 File Offset: 0x00007EE1
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x00008ED8 File Offset: 0x00007ED8
		public string ColumnUrl
		{
			get
			{
				return this._columnurl;
			}
			set
			{
				this._columnurl = value;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00008EF2 File Offset: 0x00007EF2
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x00008EE9 File Offset: 0x00007EE9
		public string ColumnUrlTarget
		{
			get
			{
				return this._columnurltarget;
			}
			set
			{
				this._columnurltarget = value;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00008F03 File Offset: 0x00007F03
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x00008EFA File Offset: 0x00007EFA
		public int ChildNum
		{
			get
			{
				return this._childnum;
			}
			set
			{
				this._childnum = value;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00008F14 File Offset: 0x00007F14
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x00008F0B File Offset: 0x00007F0B
		public int CountNum
		{
			get
			{
				return this._countnum;
			}
			set
			{
				this._countnum = value;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00008F25 File Offset: 0x00007F25
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x00008F1C File Offset: 0x00007F1C
		public string ColumnStyle
		{
			get
			{
				return this._columnstyle;
			}
			set
			{
				this._columnstyle = value;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x00008F36 File Offset: 0x00007F36
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x00008F2D File Offset: 0x00007F2D
		public string ColumnDock
		{
			get
			{
				return this._columndock;
			}
			set
			{
				this._columndock = value;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x00008F47 File Offset: 0x00007F47
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x00008F3E File Offset: 0x00007F3E
		public int ContentNum
		{
			get
			{
				return this._contentNum;
			}
			set
			{
				this._contentNum = value;
			}
		}

		// Token: 0x0400064D RID: 1613
		private int _columnid;

		// Token: 0x0400064E RID: 1614
		private string _columnname;

		// Token: 0x0400064F RID: 1615
		private int _parentid;

		// Token: 0x04000650 RID: 1616
		private string _columnpath;

		// Token: 0x04000651 RID: 1617
		private int _columndepth;

		// Token: 0x04000652 RID: 1618
		private int _columnorder;

		// Token: 0x04000653 RID: 1619
		private string _columnintro;

		// Token: 0x04000654 RID: 1620
		private Guid _applicationid;

		// Token: 0x04000655 RID: 1621
		private string _columnpic;

		// Token: 0x04000656 RID: 1622
		private string _columnurl;

		// Token: 0x04000657 RID: 1623
		private string _columnurltarget;

		// Token: 0x04000658 RID: 1624
		private int _childnum;

		// Token: 0x04000659 RID: 1625
		private int _countnum;

		// Token: 0x0400065A RID: 1626
		private string _columnstyle;

		// Token: 0x0400065B RID: 1627
		private string _columndock;

		// Token: 0x0400065C RID: 1628
		private int _contentNum;
	}
}
