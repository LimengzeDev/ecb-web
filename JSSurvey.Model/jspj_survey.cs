using System;

namespace JSSurvey.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class jspj_survey
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000021A0 File Offset: 0x000003A0
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002193 File Offset: 0x00000393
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000021C4 File Offset: 0x000003C4
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000021B8 File Offset: 0x000003B8
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000021E8 File Offset: 0x000003E8
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
		public Guid ModelId
		{
			get
			{
				return this._modelid;
			}
			set
			{
				this._modelid = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000220C File Offset: 0x0000040C
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002200 File Offset: 0x00000400
		public DateTime StartDate
		{
			get
			{
				return this._startdate;
			}
			set
			{
				this._startdate = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002230 File Offset: 0x00000430
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
		public DateTime EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002254 File Offset: 0x00000454
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		public string Memo
		{
			get
			{
				return this._memo;
			}
			set
			{
				this._memo = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002278 File Offset: 0x00000478
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000226C File Offset: 0x0000046C
		public bool IsOpen
		{
			get
			{
				return this._isopen;
			}
			set
			{
				this._isopen = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000229C File Offset: 0x0000049C
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000022C0 File Offset: 0x000004C0
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000022E4 File Offset: 0x000004E4
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000022D8 File Offset: 0x000004D8
		public int SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002308 File Offset: 0x00000508
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000022FC File Offset: 0x000004FC
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000232C File Offset: 0x0000052C
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002320 File Offset: 0x00000520
		public int DeptId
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002350 File Offset: 0x00000550
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002344 File Offset: 0x00000544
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002374 File Offset: 0x00000574
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002368 File Offset: 0x00000568
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x04000009 RID: 9
		private Guid _id;

		// Token: 0x0400000A RID: 10
		private string _title;

		// Token: 0x0400000B RID: 11
		private Guid _modelid;

		// Token: 0x0400000C RID: 12
		private DateTime _startdate;

		// Token: 0x0400000D RID: 13
		private DateTime _enddate;

		// Token: 0x0400000E RID: 14
		private string _memo;

		// Token: 0x0400000F RID: 15
		private bool _isopen;

		// Token: 0x04000010 RID: 16
		private DateTime _createdate;

		// Token: 0x04000011 RID: 17
		private Guid _createuserid;

		// Token: 0x04000012 RID: 18
		private int _schoolcolumnid;

		// Token: 0x04000013 RID: 19
		private string _schoolcolumnpath;

		// Token: 0x04000014 RID: 20
		private int _deptid;

		// Token: 0x04000015 RID: 21
		private string _deptpath;

		// Token: 0x04000016 RID: 22
		private Guid _termid;
	}
}
