using System;

namespace Trip.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class Trip_list
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002664 File Offset: 0x00000864
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002657 File Offset: 0x00000857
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002688 File Offset: 0x00000888
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000267C File Offset: 0x0000087C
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026AC File Offset: 0x000008AC
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026A0 File Offset: 0x000008A0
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026D0 File Offset: 0x000008D0
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026C4 File Offset: 0x000008C4
		public Guid Proposer
		{
			get
			{
				return this._proposer;
			}
			set
			{
				this._proposer = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026F4 File Offset: 0x000008F4
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026E8 File Offset: 0x000008E8
		public string Reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000270C File Offset: 0x0000090C
		public DateTime? TripBegin
		{
			get
			{
				return this._Tripbegin;
			}
			set
			{
				this._Tripbegin = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000273C File Offset: 0x0000093C
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002730 File Offset: 0x00000930
		public DateTime? TripEnd
		{
			get
			{
				return this._Tripend;
			}
			set
			{
				this._Tripend = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002760 File Offset: 0x00000960
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002754 File Offset: 0x00000954
		public Guid SubstituteTeacher
		{
			get
			{
				return this._substituteteacher;
			}
			set
			{
				this._substituteteacher = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002784 File Offset: 0x00000984
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002778 File Offset: 0x00000978
		public int? SubjectNum
		{
			get
			{
				return this._subjectnum;
			}
			set
			{
				this._subjectnum = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000027A8 File Offset: 0x000009A8
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000279C File Offset: 0x0000099C
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000027CC File Offset: 0x000009CC
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000027C0 File Offset: 0x000009C0
		public string CheckFlowCode
		{
			get
			{
				return this._checkflowcode;
			}
			set
			{
				this._checkflowcode = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000027F0 File Offset: 0x000009F0
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000027E4 File Offset: 0x000009E4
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002814 File Offset: 0x00000A14
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002808 File Offset: 0x00000A08
		public Guid FlowGroupId
		{
			get
			{
				return this._FlowGroupId;
			}
			set
			{
				this._FlowGroupId = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002838 File Offset: 0x00000A38
		// (set) Token: 0x06000073 RID: 115 RVA: 0x0000282C File Offset: 0x00000A2C
		public string DeptId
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000285C File Offset: 0x00000A5C
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002850 File Offset: 0x00000A50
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002880 File Offset: 0x00000A80
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002874 File Offset: 0x00000A74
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002898 File Offset: 0x00000A98
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000028B0 File Offset: 0x00000AB0
		public string Photo
		{
			get
			{
				return this._photo;
			}
			set
			{
				this._photo = value;
			}
		}

		// Token: 0x0400002A RID: 42
		private Guid _id;

		// Token: 0x0400002B RID: 43
		private int? _columnid;

		// Token: 0x0400002C RID: 44
		private string _columnpath;

		// Token: 0x0400002D RID: 45
		private Guid _proposer;

		// Token: 0x0400002E RID: 46
		private string _reason;

		// Token: 0x0400002F RID: 47
		private DateTime? _Tripbegin;

		// Token: 0x04000030 RID: 48
		private DateTime? _Tripend;

		// Token: 0x04000031 RID: 49
		private Guid _substituteteacher;

		// Token: 0x04000032 RID: 50
		private int? _subjectnum;

		// Token: 0x04000033 RID: 51
		private string _statuscode;

		// Token: 0x04000034 RID: 52
		private string _checkflowcode;

		// Token: 0x04000035 RID: 53
		private DateTime? _createtime;

		// Token: 0x04000036 RID: 54
		private Guid _FlowGroupId;

		// Token: 0x04000037 RID: 55
		private string _deptid;

		// Token: 0x04000038 RID: 56
		private string _deptpath;

		// Token: 0x04000039 RID: 57
		private string _address;

		// Token: 0x0400003A RID: 58
		private string _photo;
	}
}
