using System;

namespace XSDA.Model
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class DA_XS_Eval
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x060000FD RID: 253 RVA: 0x000028EF File Offset: 0x00000AEF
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00002909 File Offset: 0x00000B09
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00002900 File Offset: 0x00000B00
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

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000291A File Offset: 0x00000B1A
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00002911 File Offset: 0x00000B11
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

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000292B File Offset: 0x00000B2B
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00002922 File Offset: 0x00000B22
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000293C File Offset: 0x00000B3C
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00002933 File Offset: 0x00000B33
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000294D File Offset: 0x00000B4D
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00002944 File Offset: 0x00000B44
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

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000295E File Offset: 0x00000B5E
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00002955 File Offset: 0x00000B55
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

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000296F File Offset: 0x00000B6F
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00002966 File Offset: 0x00000B66
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00002980 File Offset: 0x00000B80
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00002977 File Offset: 0x00000B77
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00002991 File Offset: 0x00000B91
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00002988 File Offset: 0x00000B88
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x04000078 RID: 120
		private Guid _id;

		// Token: 0x04000079 RID: 121
		private int? _schoolcolumnid;

		// Token: 0x0400007A RID: 122
		private string _schoolcolumnpath;

		// Token: 0x0400007B RID: 123
		private string _schoolyear;

		// Token: 0x0400007C RID: 124
		private Guid _termid;

		// Token: 0x0400007D RID: 125
		private Guid _gradeid;

		// Token: 0x0400007E RID: 126
		private Guid _classid;

		// Token: 0x0400007F RID: 127
		private DateTime? _createtime;

		// Token: 0x04000080 RID: 128
		private Guid _creatoruserid;

		// Token: 0x04000081 RID: 129
		private string _title;
	}
}
