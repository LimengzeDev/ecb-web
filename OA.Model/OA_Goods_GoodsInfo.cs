using System;

namespace OA.Model
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class OA_Goods_GoodsInfo
	{
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00003F28 File Offset: 0x00002128
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00003F1F File Offset: 0x0000211F
		public int GoodsID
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

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00003F39 File Offset: 0x00002139
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00003F30 File Offset: 0x00002130
		public string GoodsNo
		{
			get
			{
				return this._goodsno;
			}
			set
			{
				this._goodsno = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00003F4A File Offset: 0x0000214A
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00003F41 File Offset: 0x00002141
		public string GoodsName
		{
			get
			{
				return this._goodsname;
			}
			set
			{
				this._goodsname = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00003F5B File Offset: 0x0000215B
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00003F52 File Offset: 0x00002152
		public decimal? GoodPrice
		{
			get
			{
				return this._goodprice;
			}
			set
			{
				this._goodprice = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00003F6C File Offset: 0x0000216C
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00003F63 File Offset: 0x00002163
		public string Specification
		{
			get
			{
				return this._specification;
			}
			set
			{
				this._specification = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00003F7D File Offset: 0x0000217D
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00003F74 File Offset: 0x00002174
		public string Unit
		{
			get
			{
				return this._unit;
			}
			set
			{
				this._unit = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00003F8E File Offset: 0x0000218E
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00003F85 File Offset: 0x00002185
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

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00003F9F File Offset: 0x0000219F
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00003F96 File Offset: 0x00002196
		public string Summary
		{
			get
			{
				return this._summary;
			}
			set
			{
				this._summary = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00003FB0 File Offset: 0x000021B0
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00003FA7 File Offset: 0x000021A7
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

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00003FC1 File Offset: 0x000021C1
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00003FB8 File Offset: 0x000021B8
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

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00003FD2 File Offset: 0x000021D2
		// (set) Token: 0x060003AF RID: 943 RVA: 0x00003FC9 File Offset: 0x000021C9
		public Guid UpdateUser
		{
			get
			{
				return this._updateuser;
			}
			set
			{
				this._updateuser = value;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00003FE3 File Offset: 0x000021E3
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x00003FDA File Offset: 0x000021DA
		public DateTime? UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00003FF4 File Offset: 0x000021F4
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x00003FEB File Offset: 0x000021EB
		public int? State
		{
			get
			{
				return this._state;
			}
			set
			{
				this._state = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00004005 File Offset: 0x00002205
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00003FFC File Offset: 0x000021FC
		public int? AreaID
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00004016 File Offset: 0x00002216
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0000400D File Offset: 0x0000220D
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00004027 File Offset: 0x00002227
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0000401E File Offset: 0x0000221E
		public int? DeptID
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x040001B9 RID: 441
		private int _goodsid;

		// Token: 0x040001BA RID: 442
		private string _goodsno;

		// Token: 0x040001BB RID: 443
		private string _goodsname;

		// Token: 0x040001BC RID: 444
		private decimal? _goodprice;

		// Token: 0x040001BD RID: 445
		private string _specification;

		// Token: 0x040001BE RID: 446
		private string _unit;

		// Token: 0x040001BF RID: 447
		private int? _goodscount;

		// Token: 0x040001C0 RID: 448
		private string _summary;

		// Token: 0x040001C1 RID: 449
		private Guid _createuser;

		// Token: 0x040001C2 RID: 450
		private DateTime? _createtime = new DateTime?(DateTime.Now);

		// Token: 0x040001C3 RID: 451
		private Guid _updateuser;

		// Token: 0x040001C4 RID: 452
		private DateTime? _updatetime;

		// Token: 0x040001C5 RID: 453
		private int? _state;

		// Token: 0x040001C6 RID: 454
		private int? _areaid;

		// Token: 0x040001C7 RID: 455
		private string _areapath;

		// Token: 0x040001C8 RID: 456
		private int? _deptid;
	}
}
