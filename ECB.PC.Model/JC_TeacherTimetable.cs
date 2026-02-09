using System;

namespace ECB.PC.Model
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class JC_TeacherTimetable
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x000083C8 File Offset: 0x000065C8
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x000083BC File Offset: 0x000065BC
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

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x000083EC File Offset: 0x000065EC
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x000083E0 File Offset: 0x000065E0
		public int? ColumnID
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

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00008410 File Offset: 0x00006610
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00008404 File Offset: 0x00006604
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

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00008434 File Offset: 0x00006634
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00008428 File Offset: 0x00006628
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00008458 File Offset: 0x00006658
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0000844C File Offset: 0x0000664C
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

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0000847C File Offset: 0x0000667C
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00008470 File Offset: 0x00006670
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

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x000084A0 File Offset: 0x000066A0
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00008494 File Offset: 0x00006694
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

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x000084C4 File Offset: 0x000066C4
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x000084B8 File Offset: 0x000066B8
		public int? Weekday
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

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000084E8 File Offset: 0x000066E8
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x000084DC File Offset: 0x000066DC
		public int? Class
		{
			get
			{
				return this._class;
			}
			set
			{
				this._class = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0000850C File Offset: 0x0000670C
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00008500 File Offset: 0x00006700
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

		// Token: 0x040002D5 RID: 725
		private Guid _id;

		// Token: 0x040002D6 RID: 726
		private int? _columnid;

		// Token: 0x040002D7 RID: 727
		private string _columnpath;

		// Token: 0x040002D8 RID: 728
		private string _teacherno;

		// Token: 0x040002D9 RID: 729
		private Guid _classid;

		// Token: 0x040002DA RID: 730
		private string _schoolyear;

		// Token: 0x040002DB RID: 731
		private Guid _termid;

		// Token: 0x040002DC RID: 732
		private int? _weekday;

		// Token: 0x040002DD RID: 733
		private int? _class;

		// Token: 0x040002DE RID: 734
		private string _subjectcode;
	}
}
