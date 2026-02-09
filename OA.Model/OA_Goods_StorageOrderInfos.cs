using System;

namespace OA.Model
{
	// Token: 0x02000031 RID: 49
	[Serializable]
	public class OA_Goods_StorageOrderInfos
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00004631 File Offset: 0x00002831
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x00004628 File Offset: 0x00002828
		public int StorageInfoID
		{
			get
			{
				return this._storageinfoid;
			}
			set
			{
				this._storageinfoid = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00004642 File Offset: 0x00002842
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x00004639 File Offset: 0x00002839
		public string StorOrderNo
		{
			get
			{
				return this._stororderno;
			}
			set
			{
				this._stororderno = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00004653 File Offset: 0x00002853
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x0000464A File Offset: 0x0000284A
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

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00004664 File Offset: 0x00002864
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x0000465B File Offset: 0x0000285B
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

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00004675 File Offset: 0x00002875
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0000466C File Offset: 0x0000286C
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

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00004686 File Offset: 0x00002886
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000467D File Offset: 0x0000287D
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

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00004697 File Offset: 0x00002897
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x0000468E File Offset: 0x0000288E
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

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x000046A8 File Offset: 0x000028A8
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x0000469F File Offset: 0x0000289F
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

		// Token: 0x0400021E RID: 542
		private int _storageinfoid;

		// Token: 0x0400021F RID: 543
		private string _stororderno;

		// Token: 0x04000220 RID: 544
		private int? _goodsid;

		// Token: 0x04000221 RID: 545
		private int? _goodscount;

		// Token: 0x04000222 RID: 546
		private decimal? _goodsprice;

		// Token: 0x04000223 RID: 547
		private decimal? _totalprice;

		// Token: 0x04000224 RID: 548
		private Guid _createuser;

		// Token: 0x04000225 RID: 549
		private DateTime? _createtime;
	}
}
