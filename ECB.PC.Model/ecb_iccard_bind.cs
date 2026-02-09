using System;

namespace ECB.PC.Model
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class ecb_iccard_bind
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000445C File Offset: 0x0000265C
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00004450 File Offset: 0x00002650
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00004480 File Offset: 0x00002680
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00004474 File Offset: 0x00002674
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

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000044A4 File Offset: 0x000026A4
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00004498 File Offset: 0x00002698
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

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600022C RID: 556 RVA: 0x000044C8 File Offset: 0x000026C8
		// (set) Token: 0x0600022B RID: 555 RVA: 0x000044BC File Offset: 0x000026BC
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

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600022E RID: 558 RVA: 0x000044EC File Offset: 0x000026EC
		// (set) Token: 0x0600022D RID: 557 RVA: 0x000044E0 File Offset: 0x000026E0
		public string CardNo
		{
			get
			{
				return this._cardno;
			}
			set
			{
				this._cardno = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00004510 File Offset: 0x00002710
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00004504 File Offset: 0x00002704
		public DateTime? UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00004534 File Offset: 0x00002734
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00004528 File Offset: 0x00002728
		public Guid UpdateUser
		{
			get
			{
				return this._updateuser;
			}
			set
			{
				this._updateuser = value;
			}
		}

		// Token: 0x0400010C RID: 268
		private Guid _id;

		// Token: 0x0400010D RID: 269
		private int _columnid;

		// Token: 0x0400010E RID: 270
		private string _columnpath;

		// Token: 0x0400010F RID: 271
		private Guid _userid;

		// Token: 0x04000110 RID: 272
		private string _cardno;

		// Token: 0x04000111 RID: 273
		private DateTime? _updatetime;

		// Token: 0x04000112 RID: 274
		private Guid _updateuser;
	}
}
