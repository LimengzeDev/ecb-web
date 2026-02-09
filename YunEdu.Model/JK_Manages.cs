using System;

namespace YunEdu.Model
{
	// Token: 0x02000050 RID: 80
	[Serializable]
	public class JK_Manages
	{
		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00006DDA File Offset: 0x00005DDA
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x00006DD1 File Offset: 0x00005DD1
		public Guid JK_ID
		{
			get
			{
				return this._jk_id;
			}
			set
			{
				this._jk_id = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00006DEB File Offset: 0x00005DEB
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x00006DE2 File Offset: 0x00005DE2
		public string JK_Name
		{
			get
			{
				return this._jk_name;
			}
			set
			{
				this._jk_name = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x00006DFC File Offset: 0x00005DFC
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x00006DF3 File Offset: 0x00005DF3
		public Guid JK_AreaId
		{
			get
			{
				return this._jk_areaid;
			}
			set
			{
				this._jk_areaid = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x00006E0D File Offset: 0x00005E0D
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x00006E04 File Offset: 0x00005E04
		public string JK_NO
		{
			get
			{
				return this._jk_no;
			}
			set
			{
				this._jk_no = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00006E1E File Offset: 0x00005E1E
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x00006E15 File Offset: 0x00005E15
		public string JK_URL
		{
			get
			{
				return this._jk_url;
			}
			set
			{
				this._jk_url = value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00006E2F File Offset: 0x00005E2F
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x00006E26 File Offset: 0x00005E26
		public string ManageName
		{
			get
			{
				return this._managename;
			}
			set
			{
				this._managename = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00006E40 File Offset: 0x00005E40
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x00006E37 File Offset: 0x00005E37
		public string ManagePwd
		{
			get
			{
				return this._managepwd;
			}
			set
			{
				this._managepwd = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00006E51 File Offset: 0x00005E51
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x00006E48 File Offset: 0x00005E48
		public bool IsEnabled
		{
			get
			{
				return this._isenabled;
			}
			set
			{
				this._isenabled = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00006E62 File Offset: 0x00005E62
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x00006E59 File Offset: 0x00005E59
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

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00006E73 File Offset: 0x00005E73
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x00006E6A File Offset: 0x00005E6A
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

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00006E84 File Offset: 0x00005E84
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00006E7B File Offset: 0x00005E7B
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

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00006E95 File Offset: 0x00005E95
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x00006E8C File Offset: 0x00005E8C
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

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00006EA6 File Offset: 0x00005EA6
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x00006E9D File Offset: 0x00005E9D
		public int SortId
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

		// Token: 0x0400047D RID: 1149
		private Guid _jk_id;

		// Token: 0x0400047E RID: 1150
		private string _jk_name;

		// Token: 0x0400047F RID: 1151
		private Guid _jk_areaid;

		// Token: 0x04000480 RID: 1152
		private string _jk_no;

		// Token: 0x04000481 RID: 1153
		private string _jk_url;

		// Token: 0x04000482 RID: 1154
		private string _managename;

		// Token: 0x04000483 RID: 1155
		private string _managepwd;

		// Token: 0x04000484 RID: 1156
		private bool _isenabled;

		// Token: 0x04000485 RID: 1157
		private int? _columnid;

		// Token: 0x04000486 RID: 1158
		private string _columnpath;

		// Token: 0x04000487 RID: 1159
		private DateTime? _createtime;

		// Token: 0x04000488 RID: 1160
		private Guid _createuserid;

		// Token: 0x04000489 RID: 1161
		private int _sortid;
	}
}
