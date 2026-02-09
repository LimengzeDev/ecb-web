using System;

namespace YunEdu.Model
{
	// Token: 0x0200005B RID: 91
	[Serializable]
	public class Payment_Records
	{
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x000076D2 File Offset: 0x000066D2
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x000076C9 File Offset: 0x000066C9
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

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x000076E3 File Offset: 0x000066E3
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x000076DA File Offset: 0x000066DA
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

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x000076F4 File Offset: 0x000066F4
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x000076EB File Offset: 0x000066EB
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

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x00007705 File Offset: 0x00006705
		// (set) Token: 0x06000A33 RID: 2611 RVA: 0x000076FC File Offset: 0x000066FC
		public Guid OrderId
		{
			get
			{
				return this._ordid;
			}
			set
			{
				this._ordid = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00007716 File Offset: 0x00006716
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x0000770D File Offset: 0x0000670D
		public DateTime? CostTime
		{
			get
			{
				return this._costtime;
			}
			set
			{
				this._costtime = value;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00007727 File Offset: 0x00006727
		// (set) Token: 0x06000A37 RID: 2615 RVA: 0x0000771E File Offset: 0x0000671E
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

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00007738 File Offset: 0x00006738
		// (set) Token: 0x06000A39 RID: 2617 RVA: 0x0000772F File Offset: 0x0000672F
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

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00007749 File Offset: 0x00006749
		// (set) Token: 0x06000A3B RID: 2619 RVA: 0x00007740 File Offset: 0x00006740
		public decimal? amount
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

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0000775A File Offset: 0x0000675A
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x00007751 File Offset: 0x00006751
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

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0000776B File Offset: 0x0000676B
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x00007762 File Offset: 0x00006762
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

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0000777C File Offset: 0x0000677C
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00007773 File Offset: 0x00006773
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

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0000778D File Offset: 0x0000678D
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x00007784 File Offset: 0x00006784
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

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0000779E File Offset: 0x0000679E
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x00007795 File Offset: 0x00006795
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

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000077AF File Offset: 0x000067AF
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x000077A6 File Offset: 0x000067A6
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

		// Token: 0x040004FD RID: 1277
		private Guid _id;

		// Token: 0x040004FE RID: 1278
		private int? _columnid;

		// Token: 0x040004FF RID: 1279
		private string _columnpath;

		// Token: 0x04000500 RID: 1280
		private Guid _ordid;

		// Token: 0x04000501 RID: 1281
		private DateTime? _costtime;

		// Token: 0x04000502 RID: 1282
		private Guid _userid;

		// Token: 0x04000503 RID: 1283
		private string _username;

		// Token: 0x04000504 RID: 1284
		private decimal? _amount;

		// Token: 0x04000505 RID: 1285
		private string _paytype;

		// Token: 0x04000506 RID: 1286
		private string _payaccount;

		// Token: 0x04000507 RID: 1287
		private string _paystatus;

		// Token: 0x04000508 RID: 1288
		private DateTime? _paytime;

		// Token: 0x04000509 RID: 1289
		private bool _ischarge;

		// Token: 0x0400050A RID: 1290
		private string _orderno;
	}
}
