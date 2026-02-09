using System;

namespace ClassBrand.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class ecb_kq_class_student
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00003240 File Offset: 0x00001440
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00003233 File Offset: 0x00001433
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00003264 File Offset: 0x00001464
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00003258 File Offset: 0x00001458
		public int ColumnId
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00003288 File Offset: 0x00001488
		// (set) Token: 0x06000109 RID: 265 RVA: 0x0000327C File Offset: 0x0000147C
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

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000032AC File Offset: 0x000014AC
		// (set) Token: 0x0600010B RID: 267 RVA: 0x000032A0 File Offset: 0x000014A0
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

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000032D0 File Offset: 0x000014D0
		// (set) Token: 0x0600010D RID: 269 RVA: 0x000032C4 File Offset: 0x000014C4
		public DateTime? SignTime
		{
			get
			{
				return this._signtime;
			}
			set
			{
				this._signtime = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000110 RID: 272 RVA: 0x000032F4 File Offset: 0x000014F4
		// (set) Token: 0x0600010F RID: 271 RVA: 0x000032E8 File Offset: 0x000014E8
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00003318 File Offset: 0x00001518
		// (set) Token: 0x06000111 RID: 273 RVA: 0x0000330C File Offset: 0x0000150C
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

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000333C File Offset: 0x0000153C
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00003330 File Offset: 0x00001530
		public int Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00003354 File Offset: 0x00001554
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000336C File Offset: 0x0000156C
		public int ClassNum
		{
			get
			{
				return this._classnum;
			}
			set
			{
				this._classnum = value;
			}
		}

		// Token: 0x0400007B RID: 123
		private Guid _id;

		// Token: 0x0400007C RID: 124
		private int _columnid;

		// Token: 0x0400007D RID: 125
		private string _columnpath;

		// Token: 0x0400007E RID: 126
		private Guid _userid;

		// Token: 0x0400007F RID: 127
		private DateTime? _signtime;

		// Token: 0x04000080 RID: 128
		private Guid _classid;

		// Token: 0x04000081 RID: 129
		private string _subjectcode;

		// Token: 0x04000082 RID: 130
		private int _status;

		// Token: 0x04000083 RID: 131
		private int _classnum;
	}
}
