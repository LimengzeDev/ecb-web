using System;

namespace YunEdu.Model
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class JC_Homeworks
	{
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000042BC File Offset: 0x000032BC
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x000042B3 File Offset: 0x000032B3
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

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x000042CD File Offset: 0x000032CD
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x000042C4 File Offset: 0x000032C4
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

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x000042DE File Offset: 0x000032DE
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x000042D5 File Offset: 0x000032D5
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

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000042EF File Offset: 0x000032EF
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x000042E6 File Offset: 0x000032E6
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

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00004300 File Offset: 0x00003300
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x000042F7 File Offset: 0x000032F7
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

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00004311 File Offset: 0x00003311
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00004308 File Offset: 0x00003308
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

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00004322 File Offset: 0x00003322
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00004319 File Offset: 0x00003319
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00004333 File Offset: 0x00003333
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0000432A File Offset: 0x0000332A
		public string Contents
		{
			get
			{
				return this._contents;
			}
			set
			{
				this._contents = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00004344 File Offset: 0x00003344
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0000433B File Offset: 0x0000333B
		public DateTime? NoteDate
		{
			get
			{
				return this._notedate;
			}
			set
			{
				this._notedate = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00004355 File Offset: 0x00003355
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0000434C File Offset: 0x0000334C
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

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00004366 File Offset: 0x00003366
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x0000435D File Offset: 0x0000335D
		public DateTime? FinishDate
		{
			get
			{
				return this._finishdate;
			}
			set
			{
				this._finishdate = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000436E File Offset: 0x0000336E
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00004376 File Offset: 0x00003376
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000437F File Offset: 0x0000337F
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00004387 File Offset: 0x00003387
		public string Pictures
		{
			get
			{
				return this._pictures;
			}
			set
			{
				this._pictures = value;
			}
		}

		// Token: 0x040001FB RID: 507
		private Guid _id;

		// Token: 0x040001FC RID: 508
		private int? _schoolcolumnid;

		// Token: 0x040001FD RID: 509
		private string _schoolcolumnpath;

		// Token: 0x040001FE RID: 510
		private Guid _gradeid;

		// Token: 0x040001FF RID: 511
		private Guid _classid;

		// Token: 0x04000200 RID: 512
		private Guid _termid;

		// Token: 0x04000201 RID: 513
		private string _subjectcode;

		// Token: 0x04000202 RID: 514
		private string _contents;

		// Token: 0x04000203 RID: 515
		private DateTime? _notedate;

		// Token: 0x04000204 RID: 516
		private Guid _userid;

		// Token: 0x04000205 RID: 517
		private DateTime? _finishdate;

		// Token: 0x04000206 RID: 518
		private string _schoolYear;

		// Token: 0x04000207 RID: 519
		private string _pictures;
	}
}
