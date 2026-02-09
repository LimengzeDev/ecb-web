using System;

namespace OA.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class OA_Finance_TravelInfo
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002CF2 File Offset: 0x00000EF2
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00002CE9 File Offset: 0x00000EE9
		public int TravelInfoID
		{
			get
			{
				return this._travelinfoid;
			}
			set
			{
				this._travelinfoid = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002D03 File Offset: 0x00000F03
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00002CFA File Offset: 0x00000EFA
		public int? TravelID
		{
			get
			{
				return this._travelid;
			}
			set
			{
				this._travelid = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00002D14 File Offset: 0x00000F14
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00002D0B File Offset: 0x00000F0B
		public string TravelInfoPlace
		{
			get
			{
				return this._travelinfoplace;
			}
			set
			{
				this._travelinfoplace = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00002D25 File Offset: 0x00000F25
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00002D1C File Offset: 0x00000F1C
		public DateTime? TravelInfoTime
		{
			get
			{
				return this._travelinfotime;
			}
			set
			{
				this._travelinfotime = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00002D36 File Offset: 0x00000F36
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00002D2D File Offset: 0x00000F2D
		public decimal? TravelInfoMoney
		{
			get
			{
				return this._travelinfomoney;
			}
			set
			{
				this._travelinfomoney = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00002D47 File Offset: 0x00000F47
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00002D3E File Offset: 0x00000F3E
		public string TravelInfoUsedFor
		{
			get
			{
				return this._travelinfousedfor;
			}
			set
			{
				this._travelinfousedfor = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00002D58 File Offset: 0x00000F58
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00002D4F File Offset: 0x00000F4F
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

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00002D69 File Offset: 0x00000F69
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00002D60 File Offset: 0x00000F60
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

		// Token: 0x040000B3 RID: 179
		private int _travelinfoid;

		// Token: 0x040000B4 RID: 180
		private int? _travelid;

		// Token: 0x040000B5 RID: 181
		private string _travelinfoplace;

		// Token: 0x040000B6 RID: 182
		private DateTime? _travelinfotime;

		// Token: 0x040000B7 RID: 183
		private decimal? _travelinfomoney;

		// Token: 0x040000B8 RID: 184
		private string _travelinfousedfor;

		// Token: 0x040000B9 RID: 185
		private Guid _createuser;

		// Token: 0x040000BA RID: 186
		private DateTime? _createtime;
	}
}
