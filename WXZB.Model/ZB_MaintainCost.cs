using System;

namespace WXZB.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class ZB_MaintainCost
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00003280 File Offset: 0x00001480
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00003273 File Offset: 0x00001473
		public int CostId
		{
			get
			{
				return this._costid;
			}
			set
			{
				this._costid = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000032A4 File Offset: 0x000014A4
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00003298 File Offset: 0x00001498
		public int? CostType
		{
			get
			{
				return this._costtype;
			}
			set
			{
				this._costtype = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000032C8 File Offset: 0x000014C8
		// (set) Token: 0x0600010D RID: 269 RVA: 0x000032BC File Offset: 0x000014BC
		public string CostName
		{
			get
			{
				return this._costname;
			}
			set
			{
				this._costname = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000110 RID: 272 RVA: 0x000032EC File Offset: 0x000014EC
		// (set) Token: 0x0600010F RID: 271 RVA: 0x000032E0 File Offset: 0x000014E0
		public string DeviceBrand
		{
			get
			{
				return this._devicebrand;
			}
			set
			{
				this._devicebrand = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00003310 File Offset: 0x00001510
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00003304 File Offset: 0x00001504
		public string DeviceModel
		{
			get
			{
				return this._devicemodel;
			}
			set
			{
				this._devicemodel = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00003334 File Offset: 0x00001534
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00003328 File Offset: 0x00001528
		public int? Quantity
		{
			get
			{
				return this._quantity;
			}
			set
			{
				this._quantity = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00003358 File Offset: 0x00001558
		// (set) Token: 0x06000115 RID: 277 RVA: 0x0000334C File Offset: 0x0000154C
		public int? Unit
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000337C File Offset: 0x0000157C
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00003370 File Offset: 0x00001570
		public decimal? Money
		{
			get
			{
				return this._money;
			}
			set
			{
				this._money = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000033A0 File Offset: 0x000015A0
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00003394 File Offset: 0x00001594
		public decimal? Warranty
		{
			get
			{
				return this._warranty;
			}
			set
			{
				this._warranty = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000033C4 File Offset: 0x000015C4
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000033B8 File Offset: 0x000015B8
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000033E8 File Offset: 0x000015E8
		// (set) Token: 0x0600011D RID: 285 RVA: 0x000033DC File Offset: 0x000015DC
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000340C File Offset: 0x0000160C
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00003400 File Offset: 0x00001600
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00003430 File Offset: 0x00001630
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00003424 File Offset: 0x00001624
		public Guid MaintainId
		{
			get
			{
				return this._maintainid;
			}
			set
			{
				this._maintainid = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00003454 File Offset: 0x00001654
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00003448 File Offset: 0x00001648
		public decimal? UnitCost
		{
			get
			{
				return this._unitcost;
			}
			set
			{
				this._unitcost = value;
			}
		}

		// Token: 0x0400007F RID: 127
		private int _costid;

		// Token: 0x04000080 RID: 128
		private int? _costtype;

		// Token: 0x04000081 RID: 129
		private string _costname;

		// Token: 0x04000082 RID: 130
		private string _devicebrand;

		// Token: 0x04000083 RID: 131
		private string _devicemodel;

		// Token: 0x04000084 RID: 132
		private int? _quantity;

		// Token: 0x04000085 RID: 133
		private int? _unit;

		// Token: 0x04000086 RID: 134
		private decimal? _money;

		// Token: 0x04000087 RID: 135
		private decimal? _warranty;

		// Token: 0x04000088 RID: 136
		private string _remark;

		// Token: 0x04000089 RID: 137
		private DateTime? _createdate;

		// Token: 0x0400008A RID: 138
		private Guid _createuser;

		// Token: 0x0400008B RID: 139
		private Guid _maintainid;

		// Token: 0x0400008C RID: 140
		private decimal? _unitcost;
	}
}
