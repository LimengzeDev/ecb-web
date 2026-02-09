using System;

namespace ECB.PC.Model
{
	// Token: 0x02000034 RID: 52
	[Serializable]
	public class ecb_TimeTable
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00006328 File Offset: 0x00004528
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0000631C File Offset: 0x0000451C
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

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0000634C File Offset: 0x0000454C
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00006340 File Offset: 0x00004540
		public int ColumnId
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

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00006370 File Offset: 0x00004570
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00006364 File Offset: 0x00004564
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

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00006394 File Offset: 0x00004594
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00006388 File Offset: 0x00004588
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

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x000063B8 File Offset: 0x000045B8
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x000063AC File Offset: 0x000045AC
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

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x000063DC File Offset: 0x000045DC
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x000063D0 File Offset: 0x000045D0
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

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00006400 File Offset: 0x00004600
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x000063F4 File Offset: 0x000045F4
		public string LessonTime
		{
			get
			{
				return this._lessontime;
			}
			set
			{
				this._lessontime = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00006424 File Offset: 0x00004624
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00006418 File Offset: 0x00004618
		public int Weekday
		{
			get
			{
				return this._weekday;
			}
			set
			{
				this._weekday = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00006448 File Offset: 0x00004648
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0000643C File Offset: 0x0000463C
		public int Number
		{
			get
			{
				return this._number;
			}
			set
			{
				this._number = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000646C File Offset: 0x0000466C
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00006460 File Offset: 0x00004660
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

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00006490 File Offset: 0x00004690
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00006484 File Offset: 0x00004684
		public Guid TeacherId
		{
			get
			{
				return this._teacherid;
			}
			set
			{
				this._teacherid = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000064B4 File Offset: 0x000046B4
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x000064A8 File Offset: 0x000046A8
		public Guid PlaceId
		{
			get
			{
				return this._placeid;
			}
			set
			{
				this._placeid = value;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000064D8 File Offset: 0x000046D8
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x000064CC File Offset: 0x000046CC
		public bool IsCover
		{
			get
			{
				return this._iscover;
			}
			set
			{
				this._iscover = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000064FC File Offset: 0x000046FC
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x000064F0 File Offset: 0x000046F0
		public string WeekType
		{
			get
			{
				return this._weektype;
			}
			set
			{
				this._weektype = value;
			}
		}

		// Token: 0x040001E9 RID: 489
		private Guid _id;

		// Token: 0x040001EA RID: 490
		private int _columnid;

		// Token: 0x040001EB RID: 491
		private string _columnpath;

		// Token: 0x040001EC RID: 492
		private Guid _termid;

		// Token: 0x040001ED RID: 493
		private Guid _gradeid;

		// Token: 0x040001EE RID: 494
		private Guid _classid;

		// Token: 0x040001EF RID: 495
		private string _lessontime;

		// Token: 0x040001F0 RID: 496
		private int _weekday;

		// Token: 0x040001F1 RID: 497
		private int _number;

		// Token: 0x040001F2 RID: 498
		private string _subjectcode;

		// Token: 0x040001F3 RID: 499
		private Guid _teacherid;

		// Token: 0x040001F4 RID: 500
		private Guid _placeid;

		// Token: 0x040001F5 RID: 501
		private bool _iscover;

		// Token: 0x040001F6 RID: 502
		private string _weektype;
	}
}
