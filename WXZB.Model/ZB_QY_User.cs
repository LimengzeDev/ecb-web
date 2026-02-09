using System;

namespace WXZB.Model
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class ZB_QY_User
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000222 RID: 546 RVA: 0x000045EC File Offset: 0x000027EC
		// (set) Token: 0x06000221 RID: 545 RVA: 0x000045DF File Offset: 0x000027DF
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
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00004610 File Offset: 0x00002810
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00004604 File Offset: 0x00002804
		public int? CompanyId
		{
			get
			{
				return this._companyid;
			}
			set
			{
				this._companyid = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00004634 File Offset: 0x00002834
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00004628 File Offset: 0x00002828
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

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00004658 File Offset: 0x00002858
		// (set) Token: 0x06000227 RID: 551 RVA: 0x0000464C File Offset: 0x0000284C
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

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000467C File Offset: 0x0000287C
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00004670 File Offset: 0x00002870
		public string QQ
		{
			get
			{
				return this._qq;
			}
			set
			{
				this._qq = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600022C RID: 556 RVA: 0x000046A0 File Offset: 0x000028A0
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00004694 File Offset: 0x00002894
		public string Phone
		{
			get
			{
				return this._phone;
			}
			set
			{
				this._phone = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600022E RID: 558 RVA: 0x000046C4 File Offset: 0x000028C4
		// (set) Token: 0x0600022D RID: 557 RVA: 0x000046B8 File Offset: 0x000028B8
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
		// (get) Token: 0x06000230 RID: 560 RVA: 0x000046E8 File Offset: 0x000028E8
		// (set) Token: 0x0600022F RID: 559 RVA: 0x000046DC File Offset: 0x000028DC
		public string Sex
		{
			get
			{
				return this._sex;
			}
			set
			{
				this._sex = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000470C File Offset: 0x0000290C
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00004700 File Offset: 0x00002900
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00004730 File Offset: 0x00002930
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00004724 File Offset: 0x00002924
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00004754 File Offset: 0x00002954
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00004748 File Offset: 0x00002948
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

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000476C File Offset: 0x0000296C
		// (set) Token: 0x06000238 RID: 568 RVA: 0x00004784 File Offset: 0x00002984
		public string CName
		{
			get
			{
				return this._cName;
			}
			set
			{
				this._cName = value;
			}
		}

		// Token: 0x04000109 RID: 265
		private Guid _id;

		// Token: 0x0400010A RID: 266
		private int? _companyid;

		// Token: 0x0400010B RID: 267
		private Guid _userid;

		// Token: 0x0400010C RID: 268
		private string _username;

		// Token: 0x0400010D RID: 269
		private string _qq;

		// Token: 0x0400010E RID: 270
		private string _phone;

		// Token: 0x0400010F RID: 271
		private string _email;

		// Token: 0x04000110 RID: 272
		private string _sex;

		// Token: 0x04000111 RID: 273
		private DateTime? _createtime;

		// Token: 0x04000112 RID: 274
		private string _columnpath;

		// Token: 0x04000113 RID: 275
		private int? _columnid;

		// Token: 0x04000114 RID: 276
		private string _cName;
	}
}
