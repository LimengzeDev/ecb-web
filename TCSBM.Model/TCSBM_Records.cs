using System;

namespace TCSBM.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class TCSBM_Records
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000021C4 File Offset: 0x000003C4
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000021B7 File Offset: 0x000003B7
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000021E8 File Offset: 0x000003E8
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000220C File Offset: 0x0000040C
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002200 File Offset: 0x00000400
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002230 File Offset: 0x00000430
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002254 File Offset: 0x00000454
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002278 File Offset: 0x00000478
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000226C File Offset: 0x0000046C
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000229C File Offset: 0x0000049C
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000022C0 File Offset: 0x000004C0
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
		public DateTime? EnrollStartTime
		{
			get
			{
				return this._enrollstarttime;
			}
			set
			{
				this._enrollstarttime = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000022E4 File Offset: 0x000004E4
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000022D8 File Offset: 0x000004D8
		public DateTime? EnrollEndTime
		{
			get
			{
				return this._enrollendtime;
			}
			set
			{
				this._enrollendtime = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002308 File Offset: 0x00000508
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000022FC File Offset: 0x000004FC
		public DateTime? QueryCheckTime
		{
			get
			{
				return this._querychecktime;
			}
			set
			{
				this._querychecktime = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000232C File Offset: 0x0000052C
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002320 File Offset: 0x00000520
		public DateTime? QueryResultTime
		{
			get
			{
				return this._queryresulttime;
			}
			set
			{
				this._queryresulttime = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002350 File Offset: 0x00000550
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002344 File Offset: 0x00000544
		public DateTime? TestDate
		{
			get
			{
				return this._testdate;
			}
			set
			{
				this._testdate = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002374 File Offset: 0x00000574
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002368 File Offset: 0x00000568
		public string TestPlace
		{
			get
			{
				return this._testplace;
			}
			set
			{
				this._testplace = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002398 File Offset: 0x00000598
		// (set) Token: 0x06000030 RID: 48 RVA: 0x0000238C File Offset: 0x0000058C
		public int? EnrolNum
		{
			get
			{
				return this._enrolnum;
			}
			set
			{
				this._enrolnum = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000023BC File Offset: 0x000005BC
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000023B0 File Offset: 0x000005B0
		public string PermitDesc
		{
			get
			{
				return this._permitdesc;
			}
			set
			{
				this._permitdesc = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000023E0 File Offset: 0x000005E0
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000023D4 File Offset: 0x000005D4
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002404 File Offset: 0x00000604
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000023F8 File Offset: 0x000005F8
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002428 File Offset: 0x00000628
		// (set) Token: 0x06000038 RID: 56 RVA: 0x0000241C File Offset: 0x0000061C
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

		// Token: 0x0400000B RID: 11
		private Guid _id;

		// Token: 0x0400000C RID: 12
		private string _name;

		// Token: 0x0400000D RID: 13
		private int? _columnid;

		// Token: 0x0400000E RID: 14
		private string _columnpath;

		// Token: 0x0400000F RID: 15
		private string _description;

		// Token: 0x04000010 RID: 16
		private DateTime? _starttime;

		// Token: 0x04000011 RID: 17
		private DateTime? _endtime;

		// Token: 0x04000012 RID: 18
		private DateTime? _enrollstarttime;

		// Token: 0x04000013 RID: 19
		private DateTime? _enrollendtime;

		// Token: 0x04000014 RID: 20
		private DateTime? _querychecktime;

		// Token: 0x04000015 RID: 21
		private DateTime? _queryresulttime;

		// Token: 0x04000016 RID: 22
		private DateTime? _testdate;

		// Token: 0x04000017 RID: 23
		private string _testplace;

		// Token: 0x04000018 RID: 24
		private int? _enrolnum;

		// Token: 0x04000019 RID: 25
		private string _permitdesc;

		// Token: 0x0400001A RID: 26
		private bool _isenable;

		// Token: 0x0400001B RID: 27
		private Guid _creator;

		// Token: 0x0400001C RID: 28
		private DateTime? _createtime;
	}
}
