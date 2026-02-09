using System;

namespace YunEdu.Model
{
	// Token: 0x02000096 RID: 150
	[Serializable]
	public class UserInfos_Teacher_History
	{
		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x0000B24B File Offset: 0x0000A24B
		// (set) Token: 0x06001118 RID: 4376 RVA: 0x0000B242 File Offset: 0x0000A242
		public Guid HistoryUserID
		{
			get
			{
				return this._historyuserid;
			}
			set
			{
				this._historyuserid = value;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0000B25C File Offset: 0x0000A25C
		// (set) Token: 0x0600111A RID: 4378 RVA: 0x0000B253 File Offset: 0x0000A253
		public bool IsGetZGZ
		{
			get
			{
				return this._isgetzgz;
			}
			set
			{
				this._isgetzgz = value;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0000B26D File Offset: 0x0000A26D
		// (set) Token: 0x0600111C RID: 4380 RVA: 0x0000B264 File Offset: 0x0000A264
		public string GetZGZTime
		{
			get
			{
				return this._getzgztime;
			}
			set
			{
				this._getzgztime = value;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x0000B27E File Offset: 0x0000A27E
		// (set) Token: 0x0600111E RID: 4382 RVA: 0x0000B275 File Offset: 0x0000A275
		public string ZGZNo
		{
			get
			{
				return this._zgzno;
			}
			set
			{
				this._zgzno = value;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x0000B28F File Offset: 0x0000A28F
		// (set) Token: 0x06001120 RID: 4384 RVA: 0x0000B286 File Offset: 0x0000A286
		public bool IsHeadteacher
		{
			get
			{
				return this._isheadteacher;
			}
			set
			{
				this._isheadteacher = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001123 RID: 4387 RVA: 0x0000B2A0 File Offset: 0x0000A2A0
		// (set) Token: 0x06001122 RID: 4386 RVA: 0x0000B297 File Offset: 0x0000A297
		public DateTime? AsHeadteacherTime
		{
			get
			{
				return this._asheadteachertime;
			}
			set
			{
				this._asheadteachertime = value;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x0000B2B1 File Offset: 0x0000A2B1
		// (set) Token: 0x06001124 RID: 4388 RVA: 0x0000B2A8 File Offset: 0x0000A2A8
		public bool IsSuperTeacher
		{
			get
			{
				return this._issuperteacher;
			}
			set
			{
				this._issuperteacher = value;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x0000B2C2 File Offset: 0x0000A2C2
		// (set) Token: 0x06001126 RID: 4390 RVA: 0x0000B2B9 File Offset: 0x0000A2B9
		public DateTime? AsSuperTeacherTime
		{
			get
			{
				return this._assuperteachertime;
			}
			set
			{
				this._assuperteachertime = value;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x0000B2D3 File Offset: 0x0000A2D3
		// (set) Token: 0x06001128 RID: 4392 RVA: 0x0000B2CA File Offset: 0x0000A2CA
		public string CurrentTeachingPeriod
		{
			get
			{
				return this._currentteachingperiod;
			}
			set
			{
				this._currentteachingperiod = value;
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0000B2E4 File Offset: 0x0000A2E4
		// (set) Token: 0x0600112A RID: 4394 RVA: 0x0000B2DB File Offset: 0x0000A2DB
		public string MainTeachingSubject
		{
			get
			{
				return this._mainteachingsubject;
			}
			set
			{
				this._mainteachingsubject = value;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0000B2F5 File Offset: 0x0000A2F5
		// (set) Token: 0x0600112C RID: 4396 RVA: 0x0000B2EC File Offset: 0x0000A2EC
		public string OtherTeachingSubject
		{
			get
			{
				return this._otherteachingsubject;
			}
			set
			{
				this._otherteachingsubject = value;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x0000B306 File Offset: 0x0000A306
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0000B2FD File Offset: 0x0000A2FD
		public int JobTitleID
		{
			get
			{
				return this._jobtitleid;
			}
			set
			{
				this._jobtitleid = value;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0000B317 File Offset: 0x0000A317
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x0000B30E File Offset: 0x0000A30E
		public DateTime JobEmployTime
		{
			get
			{
				return this._jobemploytime;
			}
			set
			{
				this._jobemploytime = value;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x0000B328 File Offset: 0x0000A328
		// (set) Token: 0x06001132 RID: 4402 RVA: 0x0000B31F File Offset: 0x0000A31F
		public string ComputerRank
		{
			get
			{
				return this._computerrank;
			}
			set
			{
				this._computerrank = value;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x0000B339 File Offset: 0x0000A339
		// (set) Token: 0x06001134 RID: 4404 RVA: 0x0000B330 File Offset: 0x0000A330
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

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x0000B34A File Offset: 0x0000A34A
		// (set) Token: 0x06001136 RID: 4406 RVA: 0x0000B341 File Offset: 0x0000A341
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x0000B35B File Offset: 0x0000A35B
		// (set) Token: 0x06001138 RID: 4408 RVA: 0x0000B352 File Offset: 0x0000A352
		public DateTime LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x0000B36C File Offset: 0x0000A36C
		// (set) Token: 0x0600113A RID: 4410 RVA: 0x0000B363 File Offset: 0x0000A363
		public int? PinJobTtileId
		{
			get
			{
				return this._pinjobttileid;
			}
			set
			{
				this._pinjobttileid = value;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x0000B37D File Offset: 0x0000A37D
		// (set) Token: 0x0600113C RID: 4412 RVA: 0x0000B374 File Offset: 0x0000A374
		public DateTime? JobTitleTime
		{
			get
			{
				return this._jobtitletime;
			}
			set
			{
				this._jobtitletime = value;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x0000B38E File Offset: 0x0000A38E
		// (set) Token: 0x0600113E RID: 4414 RVA: 0x0000B385 File Offset: 0x0000A385
		public DateTime? PinJobTitleTime
		{
			get
			{
				return this._pinjobtitletime;
			}
			set
			{
				this._pinjobtitletime = value;
			}
		}

		// Token: 0x04000857 RID: 2135
		private Guid _historyuserid;

		// Token: 0x04000858 RID: 2136
		private bool _isgetzgz;

		// Token: 0x04000859 RID: 2137
		private string _getzgztime;

		// Token: 0x0400085A RID: 2138
		private string _zgzno;

		// Token: 0x0400085B RID: 2139
		private bool _isheadteacher;

		// Token: 0x0400085C RID: 2140
		private DateTime? _asheadteachertime;

		// Token: 0x0400085D RID: 2141
		private bool _issuperteacher;

		// Token: 0x0400085E RID: 2142
		private DateTime? _assuperteachertime;

		// Token: 0x0400085F RID: 2143
		private string _currentteachingperiod;

		// Token: 0x04000860 RID: 2144
		private string _mainteachingsubject;

		// Token: 0x04000861 RID: 2145
		private string _otherteachingsubject;

		// Token: 0x04000862 RID: 2146
		private int _jobtitleid;

		// Token: 0x04000863 RID: 2147
		private DateTime _jobemploytime;

		// Token: 0x04000864 RID: 2148
		private string _computerrank;

		// Token: 0x04000865 RID: 2149
		private bool _isdelete;

		// Token: 0x04000866 RID: 2150
		private Guid _lasteditby;

		// Token: 0x04000867 RID: 2151
		private DateTime _lasteditdate = DateTime.Now;

		// Token: 0x04000868 RID: 2152
		private int? _pinjobttileid;

		// Token: 0x04000869 RID: 2153
		private DateTime? _jobtitletime;

		// Token: 0x0400086A RID: 2154
		private DateTime? _pinjobtitletime;
	}
}
