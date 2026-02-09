using System;

namespace ECB.PC.Model
{
	// Token: 0x02000035 RID: 53
	[Serializable]
	public class ecb_TimeTable_stu
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00006520 File Offset: 0x00004720
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00006514 File Offset: 0x00004714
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

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00006544 File Offset: 0x00004744
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x00006538 File Offset: 0x00004738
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

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00006568 File Offset: 0x00004768
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0000655C File Offset: 0x0000475C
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

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000658C File Offset: 0x0000478C
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00006580 File Offset: 0x00004780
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

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x000065B0 File Offset: 0x000047B0
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x000065A4 File Offset: 0x000047A4
		public Guid StudentId
		{
			get
			{
				return this._StudentId;
			}
			set
			{
				this._StudentId = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x000065D4 File Offset: 0x000047D4
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x000065C8 File Offset: 0x000047C8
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

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x000065F8 File Offset: 0x000047F8
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x000065EC File Offset: 0x000047EC
		public string ClassTypeCode
		{
			get
			{
				return this._classtypecode;
			}
			set
			{
				this._classtypecode = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000661C File Offset: 0x0000481C
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00006610 File Offset: 0x00004810
		public string SubjectNo
		{
			get
			{
				return this._subjectno;
			}
			set
			{
				this._subjectno = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00006640 File Offset: 0x00004840
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00006634 File Offset: 0x00004834
		public int? SubjectType
		{
			get
			{
				return this._subjecttype;
			}
			set
			{
				this._subjecttype = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00006664 File Offset: 0x00004864
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00006658 File Offset: 0x00004858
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

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00006688 File Offset: 0x00004888
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x0000667C File Offset: 0x0000487C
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

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x000066AC File Offset: 0x000048AC
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x000066A0 File Offset: 0x000048A0
		public int? Number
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

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x000066D0 File Offset: 0x000048D0
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x000066C4 File Offset: 0x000048C4
		public DateTime? LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x040001F7 RID: 503
		private Guid _id;

		// Token: 0x040001F8 RID: 504
		private int? _columnid;

		// Token: 0x040001F9 RID: 505
		private string _columnpath;

		// Token: 0x040001FA RID: 506
		private Guid _termid;

		// Token: 0x040001FB RID: 507
		private Guid _StudentId;

		// Token: 0x040001FC RID: 508
		private Guid _classid;

		// Token: 0x040001FD RID: 509
		private string _classtypecode;

		// Token: 0x040001FE RID: 510
		private string _subjectno;

		// Token: 0x040001FF RID: 511
		private int? _subjecttype;

		// Token: 0x04000200 RID: 512
		private Guid _teacherid;

		// Token: 0x04000201 RID: 513
		private int? _weekday;

		// Token: 0x04000202 RID: 514
		private int? _number;

		// Token: 0x04000203 RID: 515
		private DateTime? _lastedittime;
	}
}
