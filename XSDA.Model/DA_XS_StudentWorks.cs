using System;

namespace XSDA.Model
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class DA_XS_StudentWorks
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00002E2B File Offset: 0x0000102B
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00002E22 File Offset: 0x00001022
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00002E3C File Offset: 0x0000103C
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00002E33 File Offset: 0x00001033
		public int? SchoolColumnId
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

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00002E4D File Offset: 0x0000104D
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00002E44 File Offset: 0x00001044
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00002E5E File Offset: 0x0000105E
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00002E55 File Offset: 0x00001055
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00002E6F File Offset: 0x0000106F
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00002E66 File Offset: 0x00001066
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

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00002E80 File Offset: 0x00001080
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00002E77 File Offset: 0x00001077
		public Guid GradeId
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

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00002E91 File Offset: 0x00001091
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00002E88 File Offset: 0x00001088
		public Guid ClassId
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

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00002EA2 File Offset: 0x000010A2
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00002E99 File Offset: 0x00001099
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00002EB3 File Offset: 0x000010B3
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00002EAA File Offset: 0x000010AA
		public string StudentName
		{
			get
			{
				return this._studentname;
			}
			set
			{
				this._studentname = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00002EC4 File Offset: 0x000010C4
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00002EBB File Offset: 0x000010BB
		public string WorkName
		{
			get
			{
				return this._workname;
			}
			set
			{
				this._workname = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00002ED5 File Offset: 0x000010D5
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00002ECC File Offset: 0x000010CC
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

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00002EE6 File Offset: 0x000010E6
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00002EDD File Offset: 0x000010DD
		public string TeacherComment
		{
			get
			{
				return this._teachercomment;
			}
			set
			{
				this._teachercomment = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00002EF7 File Offset: 0x000010F7
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00002EEE File Offset: 0x000010EE
		public bool IsShowInClass
		{
			get
			{
				return this._isshowinclass;
			}
			set
			{
				this._isshowinclass = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00002F08 File Offset: 0x00001108
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00002EFF File Offset: 0x000010FF
		public bool IsShowInSchool
		{
			get
			{
				return this._isshowinschool;
			}
			set
			{
				this._isshowinschool = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00002F19 File Offset: 0x00001119
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00002F10 File Offset: 0x00001110
		public bool TeacherCheck
		{
			get
			{
				return this._teachercheck;
			}
			set
			{
				this._teachercheck = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00002F2A File Offset: 0x0000112A
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00002F21 File Offset: 0x00001121
		public Guid TeacherCheckUser
		{
			get
			{
				return this._teachercheckuser;
			}
			set
			{
				this._teachercheckuser = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00002F3B File Offset: 0x0000113B
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00002F32 File Offset: 0x00001132
		public DateTime? TeacherCheckDate
		{
			get
			{
				return this._teachercheckdate;
			}
			set
			{
				this._teachercheckdate = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00002F4C File Offset: 0x0000114C
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00002F43 File Offset: 0x00001143
		public bool SchoolCheck
		{
			get
			{
				return this._schoolcheck;
			}
			set
			{
				this._schoolcheck = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00002F5D File Offset: 0x0000115D
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00002F54 File Offset: 0x00001154
		public Guid SchoolCheckUser
		{
			get
			{
				return this._schoolcheckuser;
			}
			set
			{
				this._schoolcheckuser = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00002F6E File Offset: 0x0000116E
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00002F65 File Offset: 0x00001165
		public DateTime? SchoolCheckDate
		{
			get
			{
				return this._schoolcheckdate;
			}
			set
			{
				this._schoolcheckdate = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00002F7F File Offset: 0x0000117F
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00002F76 File Offset: 0x00001176
		public int? AgreeCount
		{
			get
			{
				return this._agreecount;
			}
			set
			{
				this._agreecount = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00002F90 File Offset: 0x00001190
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00002F87 File Offset: 0x00001187
		public int? DisagreeCount
		{
			get
			{
				return this._disagreecount;
			}
			set
			{
				this._disagreecount = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00002FA1 File Offset: 0x000011A1
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00002F98 File Offset: 0x00001198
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

		// Token: 0x040000C3 RID: 195
		private Guid _id;

		// Token: 0x040000C4 RID: 196
		private int? _schoolcolumnid;

		// Token: 0x040000C5 RID: 197
		private string _schoolcolumnpath;

		// Token: 0x040000C6 RID: 198
		private string _schoolyear;

		// Token: 0x040000C7 RID: 199
		private Guid _termid;

		// Token: 0x040000C8 RID: 200
		private Guid _gradeid;

		// Token: 0x040000C9 RID: 201
		private Guid _classid;

		// Token: 0x040000CA RID: 202
		private Guid _studentid;

		// Token: 0x040000CB RID: 203
		private string _studentname;

		// Token: 0x040000CC RID: 204
		private string _workname;

		// Token: 0x040000CD RID: 205
		private string _description;

		// Token: 0x040000CE RID: 206
		private string _teachercomment;

		// Token: 0x040000CF RID: 207
		private bool _isshowinclass;

		// Token: 0x040000D0 RID: 208
		private bool _isshowinschool;

		// Token: 0x040000D1 RID: 209
		private bool _teachercheck;

		// Token: 0x040000D2 RID: 210
		private Guid _teachercheckuser;

		// Token: 0x040000D3 RID: 211
		private DateTime? _teachercheckdate;

		// Token: 0x040000D4 RID: 212
		private bool _schoolcheck;

		// Token: 0x040000D5 RID: 213
		private Guid _schoolcheckuser;

		// Token: 0x040000D6 RID: 214
		private DateTime? _schoolcheckdate;

		// Token: 0x040000D7 RID: 215
		private int? _agreecount;

		// Token: 0x040000D8 RID: 216
		private int? _disagreecount;

		// Token: 0x040000D9 RID: 217
		private DateTime? _createtime;
	}
}
