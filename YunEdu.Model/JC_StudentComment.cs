using System;

namespace YunEdu.Model
{
	// Token: 0x02000039 RID: 57
	[Serializable]
	public class JC_StudentComment
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0000525F File Offset: 0x0000425F
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00005256 File Offset: 0x00004256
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

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00005270 File Offset: 0x00004270
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00005267 File Offset: 0x00004267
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

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00005281 File Offset: 0x00004281
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00005278 File Offset: 0x00004278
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

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00005292 File Offset: 0x00004292
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x00005289 File Offset: 0x00004289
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

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x000052A3 File Offset: 0x000042A3
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0000529A File Offset: 0x0000429A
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

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x000052B4 File Offset: 0x000042B4
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x000052AB File Offset: 0x000042AB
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

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x000052C5 File Offset: 0x000042C5
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x000052BC File Offset: 0x000042BC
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

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x000052D6 File Offset: 0x000042D6
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x000052CD File Offset: 0x000042CD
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

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x000052E7 File Offset: 0x000042E7
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x000052DE File Offset: 0x000042DE
		public DateTime? CommentTime
		{
			get
			{
				return this._commenttime;
			}
			set
			{
				this._commenttime = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x000052F8 File Offset: 0x000042F8
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x000052EF File Offset: 0x000042EF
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

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00005300 File Offset: 0x00004300
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x00005308 File Offset: 0x00004308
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

		// Token: 0x040002E8 RID: 744
		private Guid _id;

		// Token: 0x040002E9 RID: 745
		private int? _schoolcolumnid;

		// Token: 0x040002EA RID: 746
		private string _schoolcolumnpath;

		// Token: 0x040002EB RID: 747
		private Guid _termid;

		// Token: 0x040002EC RID: 748
		private Guid _gradeid;

		// Token: 0x040002ED RID: 749
		private Guid _classid;

		// Token: 0x040002EE RID: 750
		private Guid _studentid;

		// Token: 0x040002EF RID: 751
		private Guid _teacherid;

		// Token: 0x040002F0 RID: 752
		private DateTime? _commenttime;

		// Token: 0x040002F1 RID: 753
		private string _contents;

		// Token: 0x040002F2 RID: 754
		private string _schoolYear;
	}
}
