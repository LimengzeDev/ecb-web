using System;

namespace OA.Model
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class OA_Goods_CollectInfos
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00003E88 File Offset: 0x00002088
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00003E7F File Offset: 0x0000207F
		public int CollectInfoID
		{
			get
			{
				return this._collectinfoid;
			}
			set
			{
				this._collectinfoid = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00003E99 File Offset: 0x00002099
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00003E90 File Offset: 0x00002090
		public string CollectNo
		{
			get
			{
				return this._collectno;
			}
			set
			{
				this._collectno = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00003EAA File Offset: 0x000020AA
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00003EA1 File Offset: 0x000020A1
		public int? GoodsID
		{
			get
			{
				return this._goodsid;
			}
			set
			{
				this._goodsid = value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00003EBB File Offset: 0x000020BB
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00003EB2 File Offset: 0x000020B2
		public int? GoodsCount
		{
			get
			{
				return this._goodscount;
			}
			set
			{
				this._goodscount = value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00003ECC File Offset: 0x000020CC
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00003EC3 File Offset: 0x000020C3
		public decimal? GoodsPrice
		{
			get
			{
				return this._goodsprice;
			}
			set
			{
				this._goodsprice = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00003EDD File Offset: 0x000020DD
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00003ED4 File Offset: 0x000020D4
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00003EEE File Offset: 0x000020EE
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00003EE5 File Offset: 0x000020E5
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00003EFF File Offset: 0x000020FF
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00003EF6 File Offset: 0x000020F6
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

		// Token: 0x040001B1 RID: 433
		private int _collectinfoid;

		// Token: 0x040001B2 RID: 434
		private string _collectno;

		// Token: 0x040001B3 RID: 435
		private int? _goodsid;

		// Token: 0x040001B4 RID: 436
		private int? _goodscount;

		// Token: 0x040001B5 RID: 437
		private decimal? _goodsprice;

		// Token: 0x040001B6 RID: 438
		private decimal? _totalprice;

		// Token: 0x040001B7 RID: 439
		private Guid _createuser;

		// Token: 0x040001B8 RID: 440
		private DateTime? _createtime;
	}
}
