using System;

namespace YunEdu.Model
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class JC_StudentEvaluate
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00005319 File Offset: 0x00004319
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00005321 File Offset: 0x00004321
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

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00005333 File Offset: 0x00004333
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x0000532A File Offset: 0x0000432A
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

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00005344 File Offset: 0x00004344
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x0000533B File Offset: 0x0000433B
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

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00005355 File Offset: 0x00004355
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0000534C File Offset: 0x0000434C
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

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00005366 File Offset: 0x00004366
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0000535D File Offset: 0x0000435D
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

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00005377 File Offset: 0x00004377
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0000536E File Offset: 0x0000436E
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

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00005388 File Offset: 0x00004388
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x0000537F File Offset: 0x0000437F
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

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00005399 File Offset: 0x00004399
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00005390 File Offset: 0x00004390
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

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000053AA File Offset: 0x000043AA
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000053A1 File Offset: 0x000043A1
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

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x000053BB File Offset: 0x000043BB
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x000053B2 File Offset: 0x000043B2
		public DateTime? EvaluateTime
		{
			get
			{
				return this._evaluatetime;
			}
			set
			{
				this._evaluatetime = value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x000053CC File Offset: 0x000043CC
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x000053C3 File Offset: 0x000043C3
		public int? TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x000053DD File Offset: 0x000043DD
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x000053D4 File Offset: 0x000043D4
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

		// Token: 0x040002F3 RID: 755
		private Guid _id;

		// Token: 0x040002F4 RID: 756
		private int? _schoolcolumnid;

		// Token: 0x040002F5 RID: 757
		private string _schoolcolumnpath;

		// Token: 0x040002F6 RID: 758
		private Guid _termid;

		// Token: 0x040002F7 RID: 759
		private Guid _gradeid;

		// Token: 0x040002F8 RID: 760
		private Guid _classid;

		// Token: 0x040002F9 RID: 761
		private Guid _studentid;

		// Token: 0x040002FA RID: 762
		private Guid _teacherid;

		// Token: 0x040002FB RID: 763
		private DateTime? _evaluatetime;

		// Token: 0x040002FC RID: 764
		private int? _typecode;

		// Token: 0x040002FD RID: 765
		private string _contents;

		// Token: 0x040002FE RID: 766
		private string _schoolYear;
	}
}
