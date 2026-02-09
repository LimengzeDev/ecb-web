using System;

namespace ECB.PC.Model
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class ecb_Teaching
	{
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00006154 File Offset: 0x00004354
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00006148 File Offset: 0x00004348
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

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00006178 File Offset: 0x00004378
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000616C File Offset: 0x0000436C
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

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000619C File Offset: 0x0000439C
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00006190 File Offset: 0x00004390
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

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x000061C0 File Offset: 0x000043C0
		// (set) Token: 0x060003DF RID: 991 RVA: 0x000061B4 File Offset: 0x000043B4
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

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x000061E4 File Offset: 0x000043E4
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x000061D8 File Offset: 0x000043D8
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

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00006208 File Offset: 0x00004408
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x000061FC File Offset: 0x000043FC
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

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000622C File Offset: 0x0000442C
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x00006220 File Offset: 0x00004420
		public int? WeekClass
		{
			get
			{
				return this._weekclass;
			}
			set
			{
				this._weekclass = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00006250 File Offset: 0x00004450
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00006244 File Offset: 0x00004444
		public int? WeekEvenClassNum
		{
			get
			{
				return this._weekevenclassnum;
			}
			set
			{
				this._weekevenclassnum = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00006274 File Offset: 0x00004474
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00006268 File Offset: 0x00004468
		public int? AlwayEvenClassNum
		{
			get
			{
				return this._alwayevenclassnum;
			}
			set
			{
				this._alwayevenclassnum = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00006298 File Offset: 0x00004498
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0000628C File Offset: 0x0000448C
		public int? WXWeekClass
		{
			get
			{
				return this._wxweekclass;
			}
			set
			{
				this._wxweekclass = value;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x000062BC File Offset: 0x000044BC
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x000062B0 File Offset: 0x000044B0
		public string Message
		{
			get
			{
				return this._message;
			}
			set
			{
				this._message = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000062E0 File Offset: 0x000044E0
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x000062D4 File Offset: 0x000044D4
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

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00006304 File Offset: 0x00004504
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x000062F8 File Offset: 0x000044F8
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

		// Token: 0x040001DC RID: 476
		private Guid _id;

		// Token: 0x040001DD RID: 477
		private int _columnid;

		// Token: 0x040001DE RID: 478
		private string _columnpath;

		// Token: 0x040001DF RID: 479
		private string _subjectcode;

		// Token: 0x040001E0 RID: 480
		private Guid _teacherid;

		// Token: 0x040001E1 RID: 481
		private Guid _placeid;

		// Token: 0x040001E2 RID: 482
		private int? _weekclass;

		// Token: 0x040001E3 RID: 483
		private int? _weekevenclassnum;

		// Token: 0x040001E4 RID: 484
		private int? _alwayevenclassnum;

		// Token: 0x040001E5 RID: 485
		private int? _wxweekclass;

		// Token: 0x040001E6 RID: 486
		private string _message;

		// Token: 0x040001E7 RID: 487
		private Guid _gradeid;

		// Token: 0x040001E8 RID: 488
		private Guid _classid;
	}
}
