using System;

namespace XSDA.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class DA_XS_GrowAttachment
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00002C59 File Offset: 0x00000E59
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00002C50 File Offset: 0x00000E50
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

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00002C6A File Offset: 0x00000E6A
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00002C61 File Offset: 0x00000E61
		public Guid RelationId
		{
			get
			{
				return this._relationid;
			}
			set
			{
				this._relationid = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00002C7B File Offset: 0x00000E7B
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00002C72 File Offset: 0x00000E72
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00002C8C File Offset: 0x00000E8C
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00002C83 File Offset: 0x00000E83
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00002C9D File Offset: 0x00000E9D
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00002C94 File Offset: 0x00000E94
		public string FilePath
		{
			get
			{
				return this._filepath;
			}
			set
			{
				this._filepath = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00002CAE File Offset: 0x00000EAE
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00002CA5 File Offset: 0x00000EA5
		public string FileName
		{
			get
			{
				return this._filename;
			}
			set
			{
				this._filename = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00002CBF File Offset: 0x00000EBF
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00002CB6 File Offset: 0x00000EB6
		public DateTime? UploadTime
		{
			get
			{
				return this._uploadtime;
			}
			set
			{
				this._uploadtime = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00002CD0 File Offset: 0x00000ED0
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00002CC7 File Offset: 0x00000EC7
		public int? FileType
		{
			get
			{
				return this._filetype;
			}
			set
			{
				this._filetype = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00002CE1 File Offset: 0x00000EE1
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00002CD8 File Offset: 0x00000ED8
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

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00002CF2 File Offset: 0x00000EF2
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00002CE9 File Offset: 0x00000EE9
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002D03 File Offset: 0x00000F03
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00002CFA File Offset: 0x00000EFA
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

		// Token: 0x040000A9 RID: 169
		private Guid _id;

		// Token: 0x040000AA RID: 170
		private Guid _relationid;

		// Token: 0x040000AB RID: 171
		private int? _schoolcolumnid;

		// Token: 0x040000AC RID: 172
		private string _schoolcolumnpath;

		// Token: 0x040000AD RID: 173
		private string _filepath;

		// Token: 0x040000AE RID: 174
		private string _filename;

		// Token: 0x040000AF RID: 175
		private DateTime? _uploadtime;

		// Token: 0x040000B0 RID: 176
		private int? _filetype;

		// Token: 0x040000B1 RID: 177
		private string _schoolyear;

		// Token: 0x040000B2 RID: 178
		private Guid _creatoruserid;

		// Token: 0x040000B3 RID: 179
		private string _creatorname;
	}
}
