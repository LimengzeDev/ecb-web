using System;

namespace ECB.PC.Model
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public class JC_Subjects
	{
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x000081D0 File Offset: 0x000063D0
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x000081C4 File Offset: 0x000063C4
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

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x000081F4 File Offset: 0x000063F4
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x000081E8 File Offset: 0x000063E8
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

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00008218 File Offset: 0x00006418
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x0000820C File Offset: 0x0000640C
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

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0000823C File Offset: 0x0000643C
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00008230 File Offset: 0x00006430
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

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00008260 File Offset: 0x00006460
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00008254 File Offset: 0x00006454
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

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00008284 File Offset: 0x00006484
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00008278 File Offset: 0x00006478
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

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000082A8 File Offset: 0x000064A8
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0000829C File Offset: 0x0000649C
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

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000082CC File Offset: 0x000064CC
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x000082C0 File Offset: 0x000064C0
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

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x000082F0 File Offset: 0x000064F0
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x000082E4 File Offset: 0x000064E4
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00008314 File Offset: 0x00006514
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x00008308 File Offset: 0x00006508
		public DateTime? CreateDate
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

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x00008338 File Offset: 0x00006538
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0000832C File Offset: 0x0000652C
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0000835C File Offset: 0x0000655C
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x00008350 File Offset: 0x00006550
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00008380 File Offset: 0x00006580
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x00008374 File Offset: 0x00006574
		public string TName
		{
			get
			{
				return this._tname;
			}
			set
			{
				this._tname = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x000083A4 File Offset: 0x000065A4
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x00008398 File Offset: 0x00006598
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

		// Token: 0x040002C7 RID: 711
		private Guid _id;

		// Token: 0x040002C8 RID: 712
		private string _teacherno;

		// Token: 0x040002C9 RID: 713
		private int? _columnid;

		// Token: 0x040002CA RID: 714
		private string _columnpath;

		// Token: 0x040002CB RID: 715
		private Guid _termid;

		// Token: 0x040002CC RID: 716
		private Guid _gradeid;

		// Token: 0x040002CD RID: 717
		private Guid _classid;

		// Token: 0x040002CE RID: 718
		private string _subjectcode;

		// Token: 0x040002CF RID: 719
		private string _statuscode;

		// Token: 0x040002D0 RID: 720
		private DateTime? _createdate;

		// Token: 0x040002D1 RID: 721
		private DateTime? _lasteditdate;

		// Token: 0x040002D2 RID: 722
		private Guid _lasteditby;

		// Token: 0x040002D3 RID: 723
		private string _tname;

		// Token: 0x040002D4 RID: 724
		private string _schoolyear;
	}
}
