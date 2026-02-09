using System;

namespace XSDA.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class DA_XS_CommentClassTeacher
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00002D57 File Offset: 0x00000F57
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00002D4E File Offset: 0x00000F4E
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00002D68 File Offset: 0x00000F68
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00002D5F File Offset: 0x00000F5F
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

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00002D79 File Offset: 0x00000F79
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00002D70 File Offset: 0x00000F70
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

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00002D8A File Offset: 0x00000F8A
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00002D81 File Offset: 0x00000F81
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00002D9B File Offset: 0x00000F9B
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00002D92 File Offset: 0x00000F92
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00002DAC File Offset: 0x00000FAC
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00002DA3 File Offset: 0x00000FA3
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

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00002DBD File Offset: 0x00000FBD
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00002DB4 File Offset: 0x00000FB4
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00002DCE File Offset: 0x00000FCE
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00002DC5 File Offset: 0x00000FC5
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

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00002DDF File Offset: 0x00000FDF
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00002DD6 File Offset: 0x00000FD6
		public Guid CreatorUserId
		{
			get
			{
				return this._creatoruserid;
			}
			set
			{
				this._creatoruserid = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00002DF0 File Offset: 0x00000FF0
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00002DE7 File Offset: 0x00000FE7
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

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00002E01 File Offset: 0x00001001
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00002DF8 File Offset: 0x00000FF8
		public Guid CommentItemsId
		{
			get
			{
				return this._commentitemsid;
			}
			set
			{
				this._commentitemsid = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00002E12 File Offset: 0x00001012
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00002E09 File Offset: 0x00001009
		public string CommentValue
		{
			get
			{
				return this._commentvalue;
			}
			set
			{
				this._commentvalue = value;
			}
		}

		// Token: 0x040000B7 RID: 183
		private Guid _id;

		// Token: 0x040000B8 RID: 184
		private int? _schoolcolumnid;

		// Token: 0x040000B9 RID: 185
		private string _schoolcolumnpath;

		// Token: 0x040000BA RID: 186
		private string _schoolyear;

		// Token: 0x040000BB RID: 187
		private Guid _termid;

		// Token: 0x040000BC RID: 188
		private Guid _gradeid;

		// Token: 0x040000BD RID: 189
		private Guid _classid;

		// Token: 0x040000BE RID: 190
		private Guid _studentid;

		// Token: 0x040000BF RID: 191
		private Guid _creatoruserid;

		// Token: 0x040000C0 RID: 192
		private DateTime? _commenttime;

		// Token: 0x040000C1 RID: 193
		private Guid _commentitemsid;

		// Token: 0x040000C2 RID: 194
		private string _commentvalue;
	}
}
