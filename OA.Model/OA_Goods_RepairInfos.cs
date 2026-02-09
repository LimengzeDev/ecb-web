using System;

namespace OA.Model
{
	// Token: 0x0200002D RID: 45
	[Serializable]
	public class OA_Goods_RepairInfos
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00004268 File Offset: 0x00002468
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000425F File Offset: 0x0000245F
		public int RepairInfoID
		{
			get
			{
				return this._repairinfoid;
			}
			set
			{
				this._repairinfoid = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00004279 File Offset: 0x00002479
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00004270 File Offset: 0x00002470
		public string RepairNo
		{
			get
			{
				return this._repairno;
			}
			set
			{
				this._repairno = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000428A File Offset: 0x0000248A
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00004281 File Offset: 0x00002481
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

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000429B File Offset: 0x0000249B
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00004292 File Offset: 0x00002492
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

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x000042AC File Offset: 0x000024AC
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x000042A3 File Offset: 0x000024A3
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

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000042BD File Offset: 0x000024BD
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x000042B4 File Offset: 0x000024B4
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

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x000042CE File Offset: 0x000024CE
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x000042C5 File Offset: 0x000024C5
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

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x000042DF File Offset: 0x000024DF
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x000042D6 File Offset: 0x000024D6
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

		// Token: 0x040001E9 RID: 489
		private int _repairinfoid;

		// Token: 0x040001EA RID: 490
		private string _repairno;

		// Token: 0x040001EB RID: 491
		private int? _goodsid;

		// Token: 0x040001EC RID: 492
		private int? _goodscount;

		// Token: 0x040001ED RID: 493
		private decimal? _goodsprice;

		// Token: 0x040001EE RID: 494
		private decimal? _totalprice;

		// Token: 0x040001EF RID: 495
		private Guid _createuser;

		// Token: 0x040001F0 RID: 496
		private DateTime? _createtime;
	}
}
