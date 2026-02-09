using System;

namespace WXZB.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class ZB_Qrcode_Order
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00004050 File Offset: 0x00002250
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00004043 File Offset: 0x00002243
		public Guid id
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

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00004074 File Offset: 0x00002274
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00004068 File Offset: 0x00002268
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00004098 File Offset: 0x00002298
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000408C File Offset: 0x0000228C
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

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x000040BC File Offset: 0x000022BC
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x000040B0 File Offset: 0x000022B0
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

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x000040E0 File Offset: 0x000022E0
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x000040D4 File Offset: 0x000022D4
		public string Out_trade_no
		{
			get
			{
				return this._out_trade_no;
			}
			set
			{
				this._out_trade_no = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00004104 File Offset: 0x00002304
		// (set) Token: 0x060001DA RID: 474 RVA: 0x000040F8 File Offset: 0x000022F8
		public Guid ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00004128 File Offset: 0x00002328
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000411C File Offset: 0x0000231C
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

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000414C File Offset: 0x0000234C
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00004140 File Offset: 0x00002340
		public DateTime? OrderTime
		{
			get
			{
				return this._ordertime;
			}
			set
			{
				this._ordertime = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00004170 File Offset: 0x00002370
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x00004164 File Offset: 0x00002364
		public decimal? Price
		{
			get
			{
				return this._price;
			}
			set
			{
				this._price = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00004194 File Offset: 0x00002394
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x00004188 File Offset: 0x00002388
		public decimal? Total
		{
			get
			{
				return this._total;
			}
			set
			{
				this._total = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000041B8 File Offset: 0x000023B8
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x000041AC File Offset: 0x000023AC
		public int? Count
		{
			get
			{
				return this._count;
			}
			set
			{
				this._count = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000041DC File Offset: 0x000023DC
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x000041D0 File Offset: 0x000023D0
		public string OrderStatus
		{
			get
			{
				return this._orderstatus;
			}
			set
			{
				this._orderstatus = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00004200 File Offset: 0x00002400
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x000041F4 File Offset: 0x000023F4
		public string ExpressType
		{
			get
			{
				return this._expresstype;
			}
			set
			{
				this._expresstype = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00004224 File Offset: 0x00002424
		// (set) Token: 0x060001EA RID: 490 RVA: 0x00004218 File Offset: 0x00002418
		public string ExpressNo
		{
			get
			{
				return this._expressno;
			}
			set
			{
				this._expressno = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00004248 File Offset: 0x00002448
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000423C File Offset: 0x0000243C
		public string QrCodeType
		{
			get
			{
				return this._qrcodetype;
			}
			set
			{
				this._qrcodetype = value;
			}
		}

		// Token: 0x040000E2 RID: 226
		private Guid _id;

		// Token: 0x040000E3 RID: 227
		private int _columnid;

		// Token: 0x040000E4 RID: 228
		private string _columnpath;

		// Token: 0x040000E5 RID: 229
		private string _orderno;

		// Token: 0x040000E6 RID: 230
		private string _out_trade_no;

		// Token: 0x040000E7 RID: 231
		private Guid _projectid;

		// Token: 0x040000E8 RID: 232
		private Guid _userid;

		// Token: 0x040000E9 RID: 233
		private DateTime? _ordertime;

		// Token: 0x040000EA RID: 234
		private decimal? _price;

		// Token: 0x040000EB RID: 235
		private decimal? _total;

		// Token: 0x040000EC RID: 236
		private int? _count;

		// Token: 0x040000ED RID: 237
		private string _orderstatus;

		// Token: 0x040000EE RID: 238
		private string _expresstype;

		// Token: 0x040000EF RID: 239
		private string _expressno;

		// Token: 0x040000F0 RID: 240
		private string _qrcodetype;
	}
}
