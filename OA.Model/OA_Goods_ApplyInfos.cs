using System;

namespace OA.Model
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class OA_Goods_ApplyInfos
	{
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00003C9C File Offset: 0x00001E9C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x00003C93 File Offset: 0x00001E93
		public int InfoID
		{
			get
			{
				return this._infoid;
			}
			set
			{
				this._infoid = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00003CAD File Offset: 0x00001EAD
		// (set) Token: 0x06000352 RID: 850 RVA: 0x00003CA4 File Offset: 0x00001EA4
		public string ApplyNo
		{
			get
			{
				return this._applyno;
			}
			set
			{
				this._applyno = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000355 RID: 853 RVA: 0x00003CBE File Offset: 0x00001EBE
		// (set) Token: 0x06000354 RID: 852 RVA: 0x00003CB5 File Offset: 0x00001EB5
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

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00003CCF File Offset: 0x00001ECF
		// (set) Token: 0x06000356 RID: 854 RVA: 0x00003CC6 File Offset: 0x00001EC6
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

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00003CE0 File Offset: 0x00001EE0
		// (set) Token: 0x06000358 RID: 856 RVA: 0x00003CD7 File Offset: 0x00001ED7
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

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00003CF1 File Offset: 0x00001EF1
		// (set) Token: 0x0600035A RID: 858 RVA: 0x00003CE8 File Offset: 0x00001EE8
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

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00003D02 File Offset: 0x00001F02
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00003CF9 File Offset: 0x00001EF9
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00003D13 File Offset: 0x00001F13
		// (set) Token: 0x0600035E RID: 862 RVA: 0x00003D0A File Offset: 0x00001F0A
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

		// Token: 0x04000195 RID: 405
		private int _infoid;

		// Token: 0x04000196 RID: 406
		private string _applyno;

		// Token: 0x04000197 RID: 407
		private int? _goodsid;

		// Token: 0x04000198 RID: 408
		private int? _goodscount;

		// Token: 0x04000199 RID: 409
		private decimal? _goodsprice;

		// Token: 0x0400019A RID: 410
		private decimal? _totalprice;

		// Token: 0x0400019B RID: 411
		private Guid _createuser;

		// Token: 0x0400019C RID: 412
		private DateTime? _createtime;
	}
}
