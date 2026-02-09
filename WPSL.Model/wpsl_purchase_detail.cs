using System;
using System.Collections.Generic;

namespace WPSL.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class wpsl_purchase_detail
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00002B11 File Offset: 0x00000D11
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00002B08 File Offset: 0x00000D08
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00002B22 File Offset: 0x00000D22
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00002B19 File Offset: 0x00000D19
		public string PurchaseNo
		{
			get
			{
				return this._purchaseno;
			}
			set
			{
				this._purchaseno = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00002B33 File Offset: 0x00000D33
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00002B2A File Offset: 0x00000D2A
		public int? ColumnId
		{
			get
			{
				return this._columnId;
			}
			set
			{
				this._columnId = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002B44 File Offset: 0x00000D44
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00002B3B File Offset: 0x00000D3B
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00002B55 File Offset: 0x00000D55
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00002B4C File Offset: 0x00000D4C
		public string SerialNo
		{
			get
			{
				return this._serialno;
			}
			set
			{
				this._serialno = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00002B66 File Offset: 0x00000D66
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00002B5D File Offset: 0x00000D5D
		public int? Num
		{
			get
			{
				return this._num;
			}
			set
			{
				this._num = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00002B77 File Offset: 0x00000D77
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00002B6E File Offset: 0x00000D6E
		public int? PurchaseNum
		{
			get
			{
				return this._purchaseNum;
			}
			set
			{
				this._purchaseNum = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00002B88 File Offset: 0x00000D88
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00002B7F File Offset: 0x00000D7F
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00002B99 File Offset: 0x00000D99
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00002B90 File Offset: 0x00000D90
		public decimal? TotalPrice
		{
			get
			{
				return this._totalprice;
			}
			set
			{
				this._totalprice = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00002BAA File Offset: 0x00000DAA
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00002BA1 File Offset: 0x00000DA1
		public decimal? EstimatePrice
		{
			get
			{
				return this._estimateprice;
			}
			set
			{
				this._estimateprice = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00002BBB File Offset: 0x00000DBB
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00002BB2 File Offset: 0x00000DB2
		public decimal? EstimateTotalPrice
		{
			get
			{
				return this._estimatetotalprice;
			}
			set
			{
				this._estimatetotalprice = value;
			}
		}

		// Token: 0x04000098 RID: 152
		private Guid _id;

		// Token: 0x04000099 RID: 153
		private string _purchaseno;

		// Token: 0x0400009A RID: 154
		private int? _columnId;

		// Token: 0x0400009B RID: 155
		private string _columnpath;

		// Token: 0x0400009C RID: 156
		private string _serialno;

		// Token: 0x0400009D RID: 157
		private int? _num;

		// Token: 0x0400009E RID: 158
		private int? _purchaseNum;

		// Token: 0x0400009F RID: 159
		private decimal? _price;

		// Token: 0x040000A0 RID: 160
		private decimal? _totalprice;

		// Token: 0x040000A1 RID: 161
		private decimal? _estimateprice;

		// Token: 0x040000A2 RID: 162
		private decimal? _estimatetotalprice;

		// Token: 0x040000A3 RID: 163
		private List<wpsl_purchase_files> _goodsfilelist;
	}
}
