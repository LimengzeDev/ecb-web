using System;

namespace ECB.PC.Model
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class ecb_classSubjectRepresent
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00003288 File Offset: 0x00001488
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000327C File Offset: 0x0000147C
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

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000032AC File Offset: 0x000014AC
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000032A0 File Offset: 0x000014A0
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000032D0 File Offset: 0x000014D0
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000032C4 File Offset: 0x000014C4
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000032F4 File Offset: 0x000014F4
		// (set) Token: 0x06000118 RID: 280 RVA: 0x000032E8 File Offset: 0x000014E8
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00003318 File Offset: 0x00001518
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000330C File Offset: 0x0000150C
		public DateTime? CreatDate
		{
			get
			{
				return this._creatdate;
			}
			set
			{
				this._creatdate = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000333C File Offset: 0x0000153C
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00003330 File Offset: 0x00001530
		public Guid CreatUserId
		{
			get
			{
				return this._creatuserid;
			}
			set
			{
				this._creatuserid = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00003360 File Offset: 0x00001560
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00003354 File Offset: 0x00001554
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

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00003384 File Offset: 0x00001584
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00003378 File Offset: 0x00001578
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

		// Token: 0x04000089 RID: 137
		private Guid _id;

		// Token: 0x0400008A RID: 138
		private string _subjectcode;

		// Token: 0x0400008B RID: 139
		private Guid _classid;

		// Token: 0x0400008C RID: 140
		private Guid _studentid;

		// Token: 0x0400008D RID: 141
		private DateTime? _creatdate;

		// Token: 0x0400008E RID: 142
		private Guid _creatuserid;

		// Token: 0x0400008F RID: 143
		private int? _columnid;

		// Token: 0x04000090 RID: 144
		private string _columnpath;
	}
}
