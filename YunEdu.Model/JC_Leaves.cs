using System;

namespace YunEdu.Model
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class JC_Leaves
	{
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00004193 File Offset: 0x00003193
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0000418A File Offset: 0x0000318A
		public Guid ID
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

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x000041A4 File Offset: 0x000031A4
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x0000419B File Offset: 0x0000319B
		public int? SchoolColumnID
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

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000041B5 File Offset: 0x000031B5
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x000041AC File Offset: 0x000031AC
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

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x000041C6 File Offset: 0x000031C6
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x000041BD File Offset: 0x000031BD
		public Guid GradeID
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x000041D7 File Offset: 0x000031D7
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x000041CE File Offset: 0x000031CE
		public Guid ClassID
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x000041E8 File Offset: 0x000031E8
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x000041DF File Offset: 0x000031DF
		public Guid TermID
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

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x000041F9 File Offset: 0x000031F9
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x000041F0 File Offset: 0x000031F0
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

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000420A File Offset: 0x0000320A
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00004201 File Offset: 0x00003201
		public string UserTypeCode
		{
			get
			{
				return this._usertypecode;
			}
			set
			{
				this._usertypecode = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000421B File Offset: 0x0000321B
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00004212 File Offset: 0x00003212
		public string LeaveTypeCode
		{
			get
			{
				return this._leavetypecode;
			}
			set
			{
				this._leavetypecode = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0000422C File Offset: 0x0000322C
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00004223 File Offset: 0x00003223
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

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000423D File Offset: 0x0000323D
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x00004234 File Offset: 0x00003234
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

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000424E File Offset: 0x0000324E
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00004245 File Offset: 0x00003245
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

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000425F File Offset: 0x0000325F
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00004256 File Offset: 0x00003256
		public bool IsPass
		{
			get
			{
				return this._ispass;
			}
			set
			{
				this._ispass = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00004270 File Offset: 0x00003270
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00004267 File Offset: 0x00003267
		public Guid IsPassBy
		{
			get
			{
				return this._ispassby;
			}
			set
			{
				this._ispassby = value;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00004281 File Offset: 0x00003281
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00004278 File Offset: 0x00003278
		public DateTime? IsPassDate
		{
			get
			{
				return this._ispassdate;
			}
			set
			{
				this._ispassdate = value;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00004292 File Offset: 0x00003292
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00004289 File Offset: 0x00003289
		public bool IsSmsNote
		{
			get
			{
				return this._issmsnote;
			}
			set
			{
				this._issmsnote = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000042A3 File Offset: 0x000032A3
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000429A File Offset: 0x0000329A
		public bool IsInnerNote
		{
			get
			{
				return this._isinnernote;
			}
			set
			{
				this._isinnernote = value;
			}
		}

		// Token: 0x040001E9 RID: 489
		private Guid _id;

		// Token: 0x040001EA RID: 490
		private int? _schoolcolumnid;

		// Token: 0x040001EB RID: 491
		private string _schoolcolumnpath;

		// Token: 0x040001EC RID: 492
		private Guid _gradeid;

		// Token: 0x040001ED RID: 493
		private Guid _classid;

		// Token: 0x040001EE RID: 494
		private Guid _termid;

		// Token: 0x040001EF RID: 495
		private Guid _userid;

		// Token: 0x040001F0 RID: 496
		private string _usertypecode;

		// Token: 0x040001F1 RID: 497
		private string _leavetypecode;

		// Token: 0x040001F2 RID: 498
		private string _leavereason;

		// Token: 0x040001F3 RID: 499
		private DateTime? _begintime;

		// Token: 0x040001F4 RID: 500
		private DateTime? _endtime;

		// Token: 0x040001F5 RID: 501
		private bool _ispass;

		// Token: 0x040001F6 RID: 502
		private Guid _ispassby;

		// Token: 0x040001F7 RID: 503
		private DateTime? _ispassdate;

		// Token: 0x040001F8 RID: 504
		private bool _issmsnote;

		// Token: 0x040001F9 RID: 505
		private bool _isinnernote;

		// Token: 0x040001FA RID: 506
		public string SchoolYear;
	}
}
