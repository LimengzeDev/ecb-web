using System;

namespace YunEdu.Model
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class JC_ChangeClass
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000348E File Offset: 0x0000248E
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00003496 File Offset: 0x00002496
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

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000265 RID: 613 RVA: 0x000034A8 File Offset: 0x000024A8
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000349F File Offset: 0x0000249F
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

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000267 RID: 615 RVA: 0x000034B9 File Offset: 0x000024B9
		// (set) Token: 0x06000266 RID: 614 RVA: 0x000034B0 File Offset: 0x000024B0
		public Guid UserId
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

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000269 RID: 617 RVA: 0x000034CA File Offset: 0x000024CA
		// (set) Token: 0x06000268 RID: 616 RVA: 0x000034C1 File Offset: 0x000024C1
		public Guid FromClassId
		{
			get
			{
				return this._fromclassid;
			}
			set
			{
				this._fromclassid = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600026B RID: 619 RVA: 0x000034DB File Offset: 0x000024DB
		// (set) Token: 0x0600026A RID: 618 RVA: 0x000034D2 File Offset: 0x000024D2
		public Guid ToClassId
		{
			get
			{
				return this._toclassid;
			}
			set
			{
				this._toclassid = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600026D RID: 621 RVA: 0x000034EC File Offset: 0x000024EC
		// (set) Token: 0x0600026C RID: 620 RVA: 0x000034E3 File Offset: 0x000024E3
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

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600026F RID: 623 RVA: 0x000034FD File Offset: 0x000024FD
		// (set) Token: 0x0600026E RID: 622 RVA: 0x000034F4 File Offset: 0x000024F4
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

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000350E File Offset: 0x0000250E
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00003505 File Offset: 0x00002505
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000351F File Offset: 0x0000251F
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00003516 File Offset: 0x00002516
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

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00003530 File Offset: 0x00002530
		// (set) Token: 0x06000274 RID: 628 RVA: 0x00003527 File Offset: 0x00002527
		public string Reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00003541 File Offset: 0x00002541
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00003538 File Offset: 0x00002538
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

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00003552 File Offset: 0x00002552
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00003549 File Offset: 0x00002549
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

		// Token: 0x04000127 RID: 295
		private Guid _id;

		// Token: 0x04000128 RID: 296
		private Guid _userid;

		// Token: 0x04000129 RID: 297
		private Guid _fromclassid;

		// Token: 0x0400012A RID: 298
		private Guid _toclassid;

		// Token: 0x0400012B RID: 299
		private int? _columnid;

		// Token: 0x0400012C RID: 300
		private string _columnpath;

		// Token: 0x0400012D RID: 301
		private Guid _createuserid;

		// Token: 0x0400012E RID: 302
		private DateTime? _createdate;

		// Token: 0x0400012F RID: 303
		private string _reason;

		// Token: 0x04000130 RID: 304
		private Guid _termid;

		// Token: 0x04000131 RID: 305
		private Guid _gradeid;

		// Token: 0x04000132 RID: 306
		private string _schoolYear;
	}
}
