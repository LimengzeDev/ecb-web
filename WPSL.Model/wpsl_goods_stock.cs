using System;

namespace WPSL.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class wpsl_goods_stock
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000FA RID: 250 RVA: 0x000028A4 File Offset: 0x00000AA4
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x0000289B File Offset: 0x00000A9B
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000028B5 File Offset: 0x00000AB5
		// (set) Token: 0x060000FB RID: 251 RVA: 0x000028AC File Offset: 0x00000AAC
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000028C6 File Offset: 0x00000AC6
		// (set) Token: 0x060000FD RID: 253 RVA: 0x000028BD File Offset: 0x00000ABD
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000028D7 File Offset: 0x00000AD7
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000028CE File Offset: 0x00000ACE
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

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000028E8 File Offset: 0x00000AE8
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000028DF File Offset: 0x00000ADF
		public int? StockNum
		{
			get
			{
				return this._stocknum;
			}
			set
			{
				this._stocknum = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000104 RID: 260 RVA: 0x000028F9 File Offset: 0x00000AF9
		// (set) Token: 0x06000103 RID: 259 RVA: 0x000028F0 File Offset: 0x00000AF0
		public int? PreDeliverStockNum
		{
			get
			{
				return this._predeliverstocknum;
			}
			set
			{
				this._predeliverstocknum = value;
			}
		}

		// Token: 0x04000076 RID: 118
		private Guid _id;

		// Token: 0x04000077 RID: 119
		private string _serialno;

		// Token: 0x04000078 RID: 120
		private int? _columnId;

		// Token: 0x04000079 RID: 121
		private string _columnpath;

		// Token: 0x0400007A RID: 122
		private int? _stocknum;

		// Token: 0x0400007B RID: 123
		private int? _predeliverstocknum;
	}
}
