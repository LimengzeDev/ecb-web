using System;

namespace XSDA.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class DA_XS_FeaturedActivities
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00002B85 File Offset: 0x00000D85
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00002B7C File Offset: 0x00000D7C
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00002B96 File Offset: 0x00000D96
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00002B8D File Offset: 0x00000D8D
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00002BA7 File Offset: 0x00000DA7
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00002B9E File Offset: 0x00000D9E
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00002BB8 File Offset: 0x00000DB8
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00002BAF File Offset: 0x00000DAF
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

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00002BC9 File Offset: 0x00000DC9
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00002BC0 File Offset: 0x00000DC0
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

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00002BDA File Offset: 0x00000DDA
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00002BD1 File Offset: 0x00000DD1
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00002BEB File Offset: 0x00000DEB
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00002BE2 File Offset: 0x00000DE2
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00002BFC File Offset: 0x00000DFC
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00002BF3 File Offset: 0x00000DF3
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00002C0D File Offset: 0x00000E0D
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00002C04 File Offset: 0x00000E04
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002C1E File Offset: 0x00000E1E
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00002C15 File Offset: 0x00000E15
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002C2F File Offset: 0x00000E2F
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00002C26 File Offset: 0x00000E26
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00002C40 File Offset: 0x00000E40
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00002C37 File Offset: 0x00000E37
		public string CreatorName
		{
			get
			{
				return this._creatorname;
			}
			set
			{
				this._creatorname = value;
			}
		}

		// Token: 0x0400009D RID: 157
		private Guid _id;

		// Token: 0x0400009E RID: 158
		private int? _schoolcolumnid;

		// Token: 0x0400009F RID: 159
		private string _schoolcolumnpath;

		// Token: 0x040000A0 RID: 160
		private string _schoolyear;

		// Token: 0x040000A1 RID: 161
		private Guid _termid;

		// Token: 0x040000A2 RID: 162
		private Guid _gradeid;

		// Token: 0x040000A3 RID: 163
		private Guid _classid;

		// Token: 0x040000A4 RID: 164
		private string _name;

		// Token: 0x040000A5 RID: 165
		private string _description;

		// Token: 0x040000A6 RID: 166
		private Guid _creatoruserid;

		// Token: 0x040000A7 RID: 167
		private DateTime? _createtime;

		// Token: 0x040000A8 RID: 168
		private string _creatorname;
	}
}
