using System;

namespace YunEdu.Model
{
	// Token: 0x0200005A RID: 90
	[Serializable]
	public class Payment_Orders
	{
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x000075ED File Offset: 0x000065ED
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x000075E4 File Offset: 0x000065E4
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

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x000075FE File Offset: 0x000065FE
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x000075F5 File Offset: 0x000065F5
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

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0000760F File Offset: 0x0000660F
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x00007606 File Offset: 0x00006606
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

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00007620 File Offset: 0x00006620
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x00007617 File Offset: 0x00006617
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

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00007631 File Offset: 0x00006631
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x00007628 File Offset: 0x00006628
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

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00007642 File Offset: 0x00006642
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x00007639 File Offset: 0x00006639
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

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00007653 File Offset: 0x00006653
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0000764A File Offset: 0x0000664A
		public DateTime OrderTime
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

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00007664 File Offset: 0x00006664
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x0000765B File Offset: 0x0000665B
		public Guid ModuleId
		{
			get
			{
				return this._moduleid;
			}
			set
			{
				this._moduleid = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00007675 File Offset: 0x00006675
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x0000766C File Offset: 0x0000666C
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

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00007686 File Offset: 0x00006686
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x0000767D File Offset: 0x0000667D
		public decimal Price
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

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x00007697 File Offset: 0x00006697
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x0000768E File Offset: 0x0000668E
		public decimal Total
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

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x000076A8 File Offset: 0x000066A8
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x0000769F File Offset: 0x0000669F
		public int PayPriceId
		{
			get
			{
				return this._paypriceid;
			}
			set
			{
				this._paypriceid = value;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x000076B9 File Offset: 0x000066B9
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x000076B0 File Offset: 0x000066B0
		public string Status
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

		// Token: 0x040004F0 RID: 1264
		private Guid _id;

		// Token: 0x040004F1 RID: 1265
		private int? _columnid;

		// Token: 0x040004F2 RID: 1266
		private string _columnpath;

		// Token: 0x040004F3 RID: 1267
		private string _orderno;

		// Token: 0x040004F4 RID: 1268
		private string _out_trade_no;

		// Token: 0x040004F5 RID: 1269
		private Guid _userid;

		// Token: 0x040004F6 RID: 1270
		private DateTime _ordertime;

		// Token: 0x040004F7 RID: 1271
		private Guid _moduleid;

		// Token: 0x040004F8 RID: 1272
		private int? _count;

		// Token: 0x040004F9 RID: 1273
		private decimal _price;

		// Token: 0x040004FA RID: 1274
		private decimal _total;

		// Token: 0x040004FB RID: 1275
		private int _paypriceid;

		// Token: 0x040004FC RID: 1276
		private string _status;
	}
}
