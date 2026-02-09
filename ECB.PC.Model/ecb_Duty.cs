using System;

namespace ECB.PC.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class ecb_Duty
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00003ACC File Offset: 0x00001CCC
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00003AC0 File Offset: 0x00001CC0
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

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00003AF0 File Offset: 0x00001CF0
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00003AE4 File Offset: 0x00001CE4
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00003B14 File Offset: 0x00001D14
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00003B08 File Offset: 0x00001D08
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

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00003B38 File Offset: 0x00001D38
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00003B2C File Offset: 0x00001D2C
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00003B5C File Offset: 0x00001D5C
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00003B50 File Offset: 0x00001D50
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00003B80 File Offset: 0x00001D80
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00003B74 File Offset: 0x00001D74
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

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00003BA4 File Offset: 0x00001DA4
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00003B98 File Offset: 0x00001D98
		public DateTime DutyDate
		{
			get
			{
				return this._dutydate;
			}
			set
			{
				this._dutydate = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00003BC8 File Offset: 0x00001DC8
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00003BBC File Offset: 0x00001DBC
		public Guid ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00003BEC File Offset: 0x00001DEC
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00003BE0 File Offset: 0x00001DE0
		public string Mark
		{
			get
			{
				return this._mark;
			}
			set
			{
				this._mark = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00003C10 File Offset: 0x00001E10
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00003C04 File Offset: 0x00001E04
		public int? Status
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

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00003C34 File Offset: 0x00001E34
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00003C28 File Offset: 0x00001E28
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00003C58 File Offset: 0x00001E58
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00003C4C File Offset: 0x00001E4C
		public Guid LastEditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00003C7C File Offset: 0x00001E7C
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00003C70 File Offset: 0x00001E70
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

		// Token: 0x040000C8 RID: 200
		private Guid _id;

		// Token: 0x040000C9 RID: 201
		private int _columnid;

		// Token: 0x040000CA RID: 202
		private string _columnpath;

		// Token: 0x040000CB RID: 203
		private Guid _gradeid;

		// Token: 0x040000CC RID: 204
		private Guid _classid;

		// Token: 0x040000CD RID: 205
		private Guid _studentid;

		// Token: 0x040000CE RID: 206
		private DateTime _dutydate;

		// Token: 0x040000CF RID: 207
		private Guid _itemid;

		// Token: 0x040000D0 RID: 208
		private string _mark;

		// Token: 0x040000D1 RID: 209
		private int? _status;

		// Token: 0x040000D2 RID: 210
		private Guid _termid;

		// Token: 0x040000D3 RID: 211
		private Guid _lasteditor;

		// Token: 0x040000D4 RID: 212
		private DateTime? _lastedittime;
	}
}
