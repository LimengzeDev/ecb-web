using System;

namespace OA.Model
{
	// Token: 0x02000054 RID: 84
	[Serializable]
	public class OA_WorkLeave
	{
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00005EC8 File Offset: 0x000040C8
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x00005EBF File Offset: 0x000040BF
		public int LeaveID
		{
			get
			{
				return this._leaveid;
			}
			set
			{
				this._leaveid = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00005ED9 File Offset: 0x000040D9
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x00005ED0 File Offset: 0x000040D0
		public string LeaveName
		{
			get
			{
				return this._leavename;
			}
			set
			{
				this._leavename = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00005EEA File Offset: 0x000040EA
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x00005EE1 File Offset: 0x000040E1
		public Guid UserID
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

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00005EFB File Offset: 0x000040FB
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x00005EF2 File Offset: 0x000040F2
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

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00005F0C File Offset: 0x0000410C
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x00005F03 File Offset: 0x00004103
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

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00005F1D File Offset: 0x0000411D
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x00005F14 File Offset: 0x00004114
		public int? LeaveType
		{
			get
			{
				return this._leavetype;
			}
			set
			{
				this._leavetype = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00005F2E File Offset: 0x0000412E
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x00005F25 File Offset: 0x00004125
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

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00005F3F File Offset: 0x0000413F
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x00005F36 File Offset: 0x00004136
		public string LeaveReason
		{
			get
			{
				return this._leavereason;
			}
			set
			{
				this._leavereason = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00005F50 File Offset: 0x00004150
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x00005F47 File Offset: 0x00004147
		public DateTime? BeginTime
		{
			get
			{
				return this._begintime;
			}
			set
			{
				this._begintime = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00005F61 File Offset: 0x00004161
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x00005F58 File Offset: 0x00004158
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00005F72 File Offset: 0x00004172
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x00005F69 File Offset: 0x00004169
		public bool IsChecked
		{
			get
			{
				return this._ischecked;
			}
			set
			{
				this._ischecked = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00005F83 File Offset: 0x00004183
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x00005F7A File Offset: 0x0000417A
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

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00005F94 File Offset: 0x00004194
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x00005F8B File Offset: 0x0000418B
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

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00005FA5 File Offset: 0x000041A5
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x00005F9C File Offset: 0x0000419C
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

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00005FB6 File Offset: 0x000041B6
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x00005FAD File Offset: 0x000041AD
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

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00005FC7 File Offset: 0x000041C7
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x00005FBE File Offset: 0x000041BE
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

		// Token: 0x0400037D RID: 893
		private int _leaveid;

		// Token: 0x0400037E RID: 894
		private string _leavename;

		// Token: 0x0400037F RID: 895
		private Guid _userid;

		// Token: 0x04000380 RID: 896
		private int? _deptid;

		// Token: 0x04000381 RID: 897
		private string _deptname;

		// Token: 0x04000382 RID: 898
		private int? _leavetype;

		// Token: 0x04000383 RID: 899
		private DateTime? _createtime;

		// Token: 0x04000384 RID: 900
		private string _leavereason;

		// Token: 0x04000385 RID: 901
		private DateTime? _begintime;

		// Token: 0x04000386 RID: 902
		private DateTime? _endtime;

		// Token: 0x04000387 RID: 903
		private bool _ischecked;

		// Token: 0x04000388 RID: 904
		private Guid _checkuser;

		// Token: 0x04000389 RID: 905
		private string _remark;

		// Token: 0x0400038A RID: 906
		private bool _isover;

		// Token: 0x0400038B RID: 907
		private int? _areaid;

		// Token: 0x0400038C RID: 908
		private string _areapath;
	}
}
