using System;

namespace WXZB.Model
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class ZB_Qrcode_Pay_Records
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00004278 File Offset: 0x00002478
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0000426B File Offset: 0x0000246B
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000429C File Offset: 0x0000249C
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x00004290 File Offset: 0x00002490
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x000042C0 File Offset: 0x000024C0
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x000042B4 File Offset: 0x000024B4
		public string OrderNo
		{
			get
			{
				return this._orderno;
			}
			set
			{
				this._orderno = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x000042E4 File Offset: 0x000024E4
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x000042D8 File Offset: 0x000024D8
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00004308 File Offset: 0x00002508
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x000042FC File Offset: 0x000024FC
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

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000432C File Offset: 0x0000252C
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00004320 File Offset: 0x00002520
		public string UserCName
		{
			get
			{
				return this._usercname;
			}
			set
			{
				this._usercname = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00004350 File Offset: 0x00002550
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00004344 File Offset: 0x00002544
		public decimal? Amount
		{
			get
			{
				return this._amount;
			}
			set
			{
				this._amount = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00004374 File Offset: 0x00002574
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00004368 File Offset: 0x00002568
		public string PayType
		{
			get
			{
				return this._paytype;
			}
			set
			{
				this._paytype = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00004398 File Offset: 0x00002598
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000438C File Offset: 0x0000258C
		public string PayAccount
		{
			get
			{
				return this._payaccount;
			}
			set
			{
				this._payaccount = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000202 RID: 514 RVA: 0x000043BC File Offset: 0x000025BC
		// (set) Token: 0x06000201 RID: 513 RVA: 0x000043B0 File Offset: 0x000025B0
		public string PayStatus
		{
			get
			{
				return this._paystatus;
			}
			set
			{
				this._paystatus = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000204 RID: 516 RVA: 0x000043E0 File Offset: 0x000025E0
		// (set) Token: 0x06000203 RID: 515 RVA: 0x000043D4 File Offset: 0x000025D4
		public DateTime? PayTime
		{
			get
			{
				return this._paytime;
			}
			set
			{
				this._paytime = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00004404 File Offset: 0x00002604
		// (set) Token: 0x06000205 RID: 517 RVA: 0x000043F8 File Offset: 0x000025F8
		public bool IsCharge
		{
			get
			{
				return this._ischarge;
			}
			set
			{
				this._ischarge = value;
			}
		}

		// Token: 0x040000F1 RID: 241
		private int _columnid;

		// Token: 0x040000F2 RID: 242
		private string _columnpath;

		// Token: 0x040000F3 RID: 243
		private string _orderno;

		// Token: 0x040000F4 RID: 244
		private Guid _id;

		// Token: 0x040000F5 RID: 245
		private Guid _userid;

		// Token: 0x040000F6 RID: 246
		private string _usercname;

		// Token: 0x040000F7 RID: 247
		private decimal? _amount;

		// Token: 0x040000F8 RID: 248
		private string _paytype;

		// Token: 0x040000F9 RID: 249
		private string _payaccount;

		// Token: 0x040000FA RID: 250
		private string _paystatus;

		// Token: 0x040000FB RID: 251
		private DateTime? _paytime;

		// Token: 0x040000FC RID: 252
		private bool _ischarge;
	}
}
