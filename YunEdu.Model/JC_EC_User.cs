using System;

namespace YunEdu.Model
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class JC_EC_User
	{
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00003B94 File Offset: 0x00002B94
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00003B9C File Offset: 0x00002B9C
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

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00003BAE File Offset: 0x00002BAE
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00003BA5 File Offset: 0x00002BA5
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

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00003BBF File Offset: 0x00002BBF
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00003BB6 File Offset: 0x00002BB6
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

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00003BD0 File Offset: 0x00002BD0
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00003BC7 File Offset: 0x00002BC7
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00003BE1 File Offset: 0x00002BE1
		// (set) Token: 0x0600033E RID: 830 RVA: 0x00003BD8 File Offset: 0x00002BD8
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

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00003BF2 File Offset: 0x00002BF2
		// (set) Token: 0x06000340 RID: 832 RVA: 0x00003BE9 File Offset: 0x00002BE9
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00003C03 File Offset: 0x00002C03
		// (set) Token: 0x06000342 RID: 834 RVA: 0x00003BFA File Offset: 0x00002BFA
		public Guid ElectiveCoursesId
		{
			get
			{
				return this._electivecoursesid;
			}
			set
			{
				this._electivecoursesid = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000345 RID: 837 RVA: 0x00003C14 File Offset: 0x00002C14
		// (set) Token: 0x06000344 RID: 836 RVA: 0x00003C0B File Offset: 0x00002C0B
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

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00003C25 File Offset: 0x00002C25
		// (set) Token: 0x06000346 RID: 838 RVA: 0x00003C1C File Offset: 0x00002C1C
		public DateTime? EnrollTime
		{
			get
			{
				return this._enrolltime;
			}
			set
			{
				this._enrolltime = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00003C36 File Offset: 0x00002C36
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00003C2D File Offset: 0x00002C2D
		public string Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00003C47 File Offset: 0x00002C47
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00003C3E File Offset: 0x00002C3E
		public int? Rank
		{
			get
			{
				return this._rank;
			}
			set
			{
				this._rank = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00003C58 File Offset: 0x00002C58
		// (set) Token: 0x0600034C RID: 844 RVA: 0x00003C4F File Offset: 0x00002C4F
		public string Remarks
		{
			get
			{
				return this._remarks;
			}
			set
			{
				this._remarks = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00003C69 File Offset: 0x00002C69
		// (set) Token: 0x0600034E RID: 846 RVA: 0x00003C60 File Offset: 0x00002C60
		public string Evaluate
		{
			get
			{
				return this._evaluate;
			}
			set
			{
				this._evaluate = value;
			}
		}

		// Token: 0x04000191 RID: 401
		private Guid _id;

		// Token: 0x04000192 RID: 402
		private int? _schoolcolumnid;

		// Token: 0x04000193 RID: 403
		private string _schoolcolumnpath;

		// Token: 0x04000194 RID: 404
		private Guid _termid;

		// Token: 0x04000195 RID: 405
		private Guid _gradeid;

		// Token: 0x04000196 RID: 406
		private Guid _electivecoursesid;

		// Token: 0x04000197 RID: 407
		private Guid _userid;

		// Token: 0x04000198 RID: 408
		private DateTime? _enrolltime;

		// Token: 0x04000199 RID: 409
		private string _score;

		// Token: 0x0400019A RID: 410
		private int? _rank;

		// Token: 0x0400019B RID: 411
		private string _remarks;

		// Token: 0x0400019C RID: 412
		private string _evaluate;

		// Token: 0x0400019D RID: 413
		private string _schoolYear;
	}
}
