using System;

namespace YunEdu.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class Cms_Sites_Users
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000031F9 File Offset: 0x000021F9
		// (set) Token: 0x06000213 RID: 531 RVA: 0x000031F0 File Offset: 0x000021F0
		public Guid SiteUserId
		{
			get
			{
				return this._siteuserid;
			}
			set
			{
				this._siteuserid = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000320A File Offset: 0x0000220A
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00003201 File Offset: 0x00002201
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000321B File Offset: 0x0000221B
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00003212 File Offset: 0x00002212
		public Guid SiteId
		{
			get
			{
				return this._siteid;
			}
			set
			{
				this._siteid = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000322C File Offset: 0x0000222C
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00003223 File Offset: 0x00002223
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000323D File Offset: 0x0000223D
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00003234 File Offset: 0x00002234
		public int? IsAdmin
		{
			get
			{
				return this._isadmin;
			}
			set
			{
				this._isadmin = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000324E File Offset: 0x0000224E
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00003245 File Offset: 0x00002245
		public int? GroupId
		{
			get
			{
				return this._groupid;
			}
			set
			{
				this._groupid = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000325F File Offset: 0x0000225F
		// (set) Token: 0x0600021F RID: 543 RVA: 0x00003256 File Offset: 0x00002256
		public int? PingFen
		{
			get
			{
				return this._pingfen;
			}
			set
			{
				this._pingfen = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00003270 File Offset: 0x00002270
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00003267 File Offset: 0x00002267
		public DateTime? PingFenDate
		{
			get
			{
				return this._pingfendate;
			}
			set
			{
				this._pingfendate = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00003281 File Offset: 0x00002281
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00003278 File Offset: 0x00002278
		public string Achievement
		{
			get
			{
				return this._achievement;
			}
			set
			{
				this._achievement = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00003292 File Offset: 0x00002292
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00003289 File Offset: 0x00002289
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000228 RID: 552 RVA: 0x000032A3 File Offset: 0x000022A3
		// (set) Token: 0x06000227 RID: 551 RVA: 0x0000329A File Offset: 0x0000229A
		public string CnName
		{
			get
			{
				return this._cnname;
			}
			set
			{
				this._cnname = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000032B4 File Offset: 0x000022B4
		// (set) Token: 0x06000229 RID: 553 RVA: 0x000032AB File Offset: 0x000022AB
		public string Email
		{
			get
			{
				return this._email;
			}
			set
			{
				this._email = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600022C RID: 556 RVA: 0x000032C5 File Offset: 0x000022C5
		// (set) Token: 0x0600022B RID: 555 RVA: 0x000032BC File Offset: 0x000022BC
		public string TelePhone
		{
			get
			{
				return this._telephone;
			}
			set
			{
				this._telephone = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600022E RID: 558 RVA: 0x000032D6 File Offset: 0x000022D6
		// (set) Token: 0x0600022D RID: 557 RVA: 0x000032CD File Offset: 0x000022CD
		public string SchoolName
		{
			get
			{
				return this._schoolname;
			}
			set
			{
				this._schoolname = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000230 RID: 560 RVA: 0x000032E7 File Offset: 0x000022E7
		// (set) Token: 0x0600022F RID: 559 RVA: 0x000032DE File Offset: 0x000022DE
		public int? WenZhangShu
		{
			get
			{
				return this._wenzhangshu;
			}
			set
			{
				this._wenzhangshu = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000232 RID: 562 RVA: 0x000032F8 File Offset: 0x000022F8
		// (set) Token: 0x06000231 RID: 561 RVA: 0x000032EF File Offset: 0x000022EF
		public int? PingLunShu
		{
			get
			{
				return this._pinglunshu;
			}
			set
			{
				this._pinglunshu = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00003309 File Offset: 0x00002309
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00003300 File Offset: 0x00002300
		public int? BoKeShu
		{
			get
			{
				return this._bokeshu;
			}
			set
			{
				this._bokeshu = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000331A File Offset: 0x0000231A
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00003311 File Offset: 0x00002311
		public int? BBSNum1
		{
			get
			{
				return this._bbsnum1;
			}
			set
			{
				this._bbsnum1 = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000332B File Offset: 0x0000232B
		// (set) Token: 0x06000237 RID: 567 RVA: 0x00003322 File Offset: 0x00002322
		public int? BBSNum2
		{
			get
			{
				return this._bbsnum2;
			}
			set
			{
				this._bbsnum2 = value;
			}
		}

		// Token: 0x04000101 RID: 257
		private Guid _siteuserid;

		// Token: 0x04000102 RID: 258
		private Guid _userid;

		// Token: 0x04000103 RID: 259
		private Guid _siteid;

		// Token: 0x04000104 RID: 260
		private DateTime? _createdate;

		// Token: 0x04000105 RID: 261
		private int? _isadmin;

		// Token: 0x04000106 RID: 262
		private int? _groupid;

		// Token: 0x04000107 RID: 263
		private int? _pingfen;

		// Token: 0x04000108 RID: 264
		private DateTime? _pingfendate;

		// Token: 0x04000109 RID: 265
		private string _achievement;

		// Token: 0x0400010A RID: 266
		private string _username;

		// Token: 0x0400010B RID: 267
		private string _cnname;

		// Token: 0x0400010C RID: 268
		private string _email;

		// Token: 0x0400010D RID: 269
		private string _telephone;

		// Token: 0x0400010E RID: 270
		private string _schoolname;

		// Token: 0x0400010F RID: 271
		private int? _wenzhangshu;

		// Token: 0x04000110 RID: 272
		private int? _pinglunshu;

		// Token: 0x04000111 RID: 273
		private int? _bokeshu;

		// Token: 0x04000112 RID: 274
		private int? _bbsnum1;

		// Token: 0x04000113 RID: 275
		private int? _bbsnum2;
	}
}
