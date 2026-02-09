using System;

namespace YunEdu.Model
{
	// Token: 0x02000081 RID: 129
	[Serializable]
	public class BM_Areas
	{
		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00009821 File Offset: 0x00008821
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x00009829 File Offset: 0x00008829
		public bool IsMB { get; set; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x00009832 File Offset: 0x00008832
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x0000983A File Offset: 0x0000883A
		public int ColumnOrderId { get; set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x00009843 File Offset: 0x00008843
		// (set) Token: 0x06000E1A RID: 3610 RVA: 0x0000984B File Offset: 0x0000884B
		public Guid UserId { get; set; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x00009854 File Offset: 0x00008854
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x0000985C File Offset: 0x0000885C
		public string StageTypeCode { get; set; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x00009865 File Offset: 0x00008865
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x0000986D File Offset: 0x0000886D
		public int? OrderId { get; set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x0000987F File Offset: 0x0000887F
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x00009876 File Offset: 0x00008876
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

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00009890 File Offset: 0x00008890
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x00009887 File Offset: 0x00008887
		public string AreaId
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

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x000098A1 File Offset: 0x000088A1
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x00009898 File Offset: 0x00008898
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

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x000098B2 File Offset: 0x000088B2
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x000098A9 File Offset: 0x000088A9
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

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x000098C3 File Offset: 0x000088C3
		// (set) Token: 0x06000E27 RID: 3623 RVA: 0x000098BA File Offset: 0x000088BA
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

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x000098D4 File Offset: 0x000088D4
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x000098CB File Offset: 0x000088CB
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

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x000098E5 File Offset: 0x000088E5
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x000098DC File Offset: 0x000088DC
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

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x000098F6 File Offset: 0x000088F6
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x000098ED File Offset: 0x000088ED
		public int? ColumnOrder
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

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x00009907 File Offset: 0x00008907
		// (set) Token: 0x06000E2F RID: 3631 RVA: 0x000098FE File Offset: 0x000088FE
		public int? ChildNum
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

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x00009918 File Offset: 0x00008918
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x0000990F File Offset: 0x0000890F
		public string AreaComment
		{
			get
			{
				return this._areacomment;
			}
			set
			{
				this._areacomment = value;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x00009929 File Offset: 0x00008929
		// (set) Token: 0x06000E33 RID: 3635 RVA: 0x00009920 File Offset: 0x00008920
		public string AreaPwd
		{
			get
			{
				return this._areapwd;
			}
			set
			{
				this._areapwd = value;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0000993A File Offset: 0x0000893A
		// (set) Token: 0x06000E35 RID: 3637 RVA: 0x00009931 File Offset: 0x00008931
		public int IsSchool
		{
			get
			{
				return this._isschool;
			}
			set
			{
				this._isschool = value;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0000994B File Offset: 0x0000894B
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x00009942 File Offset: 0x00008942
		public string HigherDepartments
		{
			get
			{
				return this._higherdepartments;
			}
			set
			{
				this._higherdepartments = value;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0000995C File Offset: 0x0000895C
		// (set) Token: 0x06000E39 RID: 3641 RVA: 0x00009953 File Offset: 0x00008953
		public bool IsDirectlyUnder
		{
			get
			{
				return this._isdirectlyunder;
			}
			set
			{
				this._isdirectlyunder = value;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x0000996D File Offset: 0x0000896D
		// (set) Token: 0x06000E3B RID: 3643 RVA: 0x00009964 File Offset: 0x00008964
		public string SchoolProperties
		{
			get
			{
				return this._schoolproperties;
			}
			set
			{
				this._schoolproperties = value;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0000997E File Offset: 0x0000897E
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x00009975 File Offset: 0x00008975
		public string SchoolPeriod
		{
			get
			{
				return this._schoolperiod;
			}
			set
			{
				this._schoolperiod = value;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0000998F File Offset: 0x0000898F
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x00009986 File Offset: 0x00008986
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000099A0 File Offset: 0x000089A0
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x00009997 File Offset: 0x00008997
		public string Address
		{
			get
			{
				return this._address;
			}
			set
			{
				this._address = value;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x000099B1 File Offset: 0x000089B1
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x000099A8 File Offset: 0x000089A8
		public string Postcode
		{
			get
			{
				return this._postcode;
			}
			set
			{
				this._postcode = value;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x000099C2 File Offset: 0x000089C2
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x000099B9 File Offset: 0x000089B9
		public string Phone
		{
			get
			{
				return this._phone;
			}
			set
			{
				this._phone = value;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x000099CA File Offset: 0x000089CA
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x000099D2 File Offset: 0x000089D2
		public string AreaCode
		{
			get
			{
				return this._areaCode;
			}
			set
			{
				this._areaCode = value;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x000099E4 File Offset: 0x000089E4
		// (set) Token: 0x06000E49 RID: 3657 RVA: 0x000099DB File Offset: 0x000089DB
		public int PropeCode
		{
			get
			{
				return this._propecode;
			}
			set
			{
				this._propecode = value;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x000099F5 File Offset: 0x000089F5
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x000099EC File Offset: 0x000089EC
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

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x00009A06 File Offset: 0x00008A06
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x000099FD File Offset: 0x000089FD
		public int? IsSub
		{
			get
			{
				return this._issub;
			}
			set
			{
				this._issub = value;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00009A17 File Offset: 0x00008A17
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x00009A0E File Offset: 0x00008A0E
		public int? DeptId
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

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00009A28 File Offset: 0x00008A28
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x00009A1F File Offset: 0x00008A1F
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x00009A30 File Offset: 0x00008A30
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x00009A38 File Offset: 0x00008A38
		public string GroupId
		{
			get
			{
				return this._groupId;
			}
			set
			{
				this._groupId = value;
			}
		}

		// Token: 0x040006DF RID: 1759
		private int _columnid;

		// Token: 0x040006E0 RID: 1760
		private string _areaid;

		// Token: 0x040006E1 RID: 1761
		private string _areaname;

		// Token: 0x040006E2 RID: 1762
		private string _username;

		// Token: 0x040006E3 RID: 1763
		private int? _parentid;

		// Token: 0x040006E4 RID: 1764
		private string _columnpath;

		// Token: 0x040006E5 RID: 1765
		private int _columndepth;

		// Token: 0x040006E6 RID: 1766
		private int? _columnorder;

		// Token: 0x040006E7 RID: 1767
		private int? _childnum;

		// Token: 0x040006E8 RID: 1768
		private string _areacomment;

		// Token: 0x040006E9 RID: 1769
		private string _areapwd;

		// Token: 0x040006EA RID: 1770
		private int _isschool;

		// Token: 0x040006EB RID: 1771
		private string _higherdepartments;

		// Token: 0x040006EC RID: 1772
		private bool _isdirectlyunder;

		// Token: 0x040006ED RID: 1773
		private string _schoolproperties;

		// Token: 0x040006EE RID: 1774
		private string _schoolperiod;

		// Token: 0x040006EF RID: 1775
		private string _location;

		// Token: 0x040006F0 RID: 1776
		private string _address;

		// Token: 0x040006F1 RID: 1777
		private string _postcode;

		// Token: 0x040006F2 RID: 1778
		private string _phone;

		// Token: 0x040006F3 RID: 1779
		private string _areaCode;

		// Token: 0x040006F4 RID: 1780
		private int _propecode;

		// Token: 0x040006F5 RID: 1781
		private bool _isdelete;

		// Token: 0x040006F6 RID: 1782
		private int? _issub;

		// Token: 0x040006F7 RID: 1783
		private int? _deptid;

		// Token: 0x040006F8 RID: 1784
		private string _deptpath;

		// Token: 0x040006F9 RID: 1785
		private string _groupId;
	}
}
