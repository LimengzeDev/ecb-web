using System;

namespace YunEdu.Model
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	public class KQ_Configs
	{
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00006F4F File Offset: 0x00005F4F
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x00006F46 File Offset: 0x00005F46
		public Guid ConfigID
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00006F60 File Offset: 0x00005F60
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x00006F57 File Offset: 0x00005F57
		public string ConfigName
		{
			get
			{
				return this._configname;
			}
			set
			{
				this._configname = value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x00006F71 File Offset: 0x00005F71
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x00006F68 File Offset: 0x00005F68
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

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00006F82 File Offset: 0x00005F82
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x00006F79 File Offset: 0x00005F79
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

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00006F93 File Offset: 0x00005F93
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x00006F8A File Offset: 0x00005F8A
		public int? TimeSection
		{
			get
			{
				return this._timesection;
			}
			set
			{
				this._timesection = value;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00006FA4 File Offset: 0x00005FA4
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x00006F9B File Offset: 0x00005F9B
		public int? WeekId
		{
			get
			{
				return this._weekid;
			}
			set
			{
				this._weekid = value;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00006FB5 File Offset: 0x00005FB5
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x00006FAC File Offset: 0x00005FAC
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

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x00006FC6 File Offset: 0x00005FC6
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x00006FBD File Offset: 0x00005FBD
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

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00006FD7 File Offset: 0x00005FD7
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x00006FCE File Offset: 0x00005FCE
		public Guid UserId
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

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00006FE8 File Offset: 0x00005FE8
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x00006FDF File Offset: 0x00005FDF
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

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00006FF9 File Offset: 0x00005FF9
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x00006FF0 File Offset: 0x00005FF0
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x0000700A File Offset: 0x0000600A
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x00007001 File Offset: 0x00006001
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

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0000701B File Offset: 0x0000601B
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x00007012 File Offset: 0x00006012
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

		// Token: 0x04000492 RID: 1170
		private Guid _configid;

		// Token: 0x04000493 RID: 1171
		private string _configname;

		// Token: 0x04000494 RID: 1172
		private DateTime? _starttime;

		// Token: 0x04000495 RID: 1173
		private DateTime? _endtime;

		// Token: 0x04000496 RID: 1174
		private int? _timesection;

		// Token: 0x04000497 RID: 1175
		private int? _weekid;

		// Token: 0x04000498 RID: 1176
		private int? _columnid;

		// Token: 0x04000499 RID: 1177
		private string _columnpath;

		// Token: 0x0400049A RID: 1178
		private Guid _userid;

		// Token: 0x0400049B RID: 1179
		private DateTime? _createtime;

		// Token: 0x0400049C RID: 1180
		private Guid _createuserid;

		// Token: 0x0400049D RID: 1181
		private int? _deptid;

		// Token: 0x0400049E RID: 1182
		private string _deptpath;
	}
}
