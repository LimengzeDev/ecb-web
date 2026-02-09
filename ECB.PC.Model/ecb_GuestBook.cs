using System;

namespace ECB.PC.Model
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class ecb_GuestBook
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00004264 File Offset: 0x00002464
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00004258 File Offset: 0x00002458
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00004288 File Offset: 0x00002488
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000427C File Offset: 0x0000247C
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

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600020C RID: 524 RVA: 0x000042AC File Offset: 0x000024AC
		// (set) Token: 0x0600020B RID: 523 RVA: 0x000042A0 File Offset: 0x000024A0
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600020E RID: 526 RVA: 0x000042D0 File Offset: 0x000024D0
		// (set) Token: 0x0600020D RID: 525 RVA: 0x000042C4 File Offset: 0x000024C4
		public Guid SendUserId
		{
			get
			{
				return this._senduserid;
			}
			set
			{
				this._senduserid = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000042F4 File Offset: 0x000024F4
		// (set) Token: 0x0600020F RID: 527 RVA: 0x000042E8 File Offset: 0x000024E8
		public Guid ReceiveUserId
		{
			get
			{
				return this._receiveuserid;
			}
			set
			{
				this._receiveuserid = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00004318 File Offset: 0x00002518
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000430C File Offset: 0x0000250C
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000433C File Offset: 0x0000253C
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00004330 File Offset: 0x00002530
		public DateTime SendTime
		{
			get
			{
				return this._sendtime;
			}
			set
			{
				this._sendtime = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00004360 File Offset: 0x00002560
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00004354 File Offset: 0x00002554
		public int MsgType
		{
			get
			{
				return this._msgtype;
			}
			set
			{
				this._msgtype = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00004384 File Offset: 0x00002584
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00004378 File Offset: 0x00002578
		public int TimeSpan
		{
			get
			{
				return this._timespan;
			}
			set
			{
				this._timespan = value;
			}
		}

		// Token: 0x040000FE RID: 254
		private Guid _id;

		// Token: 0x040000FF RID: 255
		private int _columnid;

		// Token: 0x04000100 RID: 256
		private string _columnpath;

		// Token: 0x04000101 RID: 257
		private Guid _senduserid;

		// Token: 0x04000102 RID: 258
		private Guid _receiveuserid;

		// Token: 0x04000103 RID: 259
		private string _content;

		// Token: 0x04000104 RID: 260
		private DateTime _sendtime;

		// Token: 0x04000105 RID: 261
		private int _msgtype;

		// Token: 0x04000106 RID: 262
		private int _timespan;
	}
}
