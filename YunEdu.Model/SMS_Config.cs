using System;

namespace YunEdu.Model
{
	// Token: 0x0200006B RID: 107
	[Serializable]
	public class SMS_Config
	{
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x00008577 File Offset: 0x00007577
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x0000856E File Offset: 0x0000756E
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

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00008588 File Offset: 0x00007588
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x0000857F File Offset: 0x0000757F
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

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x00008599 File Offset: 0x00007599
		// (set) Token: 0x06000BEB RID: 3051 RVA: 0x00008590 File Offset: 0x00007590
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

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x000085AA File Offset: 0x000075AA
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x000085A1 File Offset: 0x000075A1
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

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x000085BB File Offset: 0x000075BB
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x000085B2 File Offset: 0x000075B2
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

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x000085CC File Offset: 0x000075CC
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x000085C3 File Offset: 0x000075C3
		public string ApiInterfaceg
		{
			get
			{
				return this._apiinterfaceg;
			}
			set
			{
				this._apiinterfaceg = value;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x000085DD File Offset: 0x000075DD
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x000085D4 File Offset: 0x000075D4
		public string Account
		{
			get
			{
				return this._account;
			}
			set
			{
				this._account = value;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x000085EE File Offset: 0x000075EE
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x000085E5 File Offset: 0x000075E5
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				this._password = value;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x000085FF File Offset: 0x000075FF
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x000085F6 File Offset: 0x000075F6
		public string Alipay
		{
			get
			{
				return this._alipay;
			}
			set
			{
				this._alipay = value;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00008610 File Offset: 0x00007610
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x00008607 File Offset: 0x00007607
		public string AliService
		{
			get
			{
				return this._aliservice;
			}
			set
			{
				this._aliservice = value;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x00008621 File Offset: 0x00007621
		// (set) Token: 0x06000BFB RID: 3067 RVA: 0x00008618 File Offset: 0x00007618
		public string Alipartner
		{
			get
			{
				return this._alipartner;
			}
			set
			{
				this._alipartner = value;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00008632 File Offset: 0x00007632
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x00008629 File Offset: 0x00007629
		public int? AliSignType
		{
			get
			{
				return this._alisigntype;
			}
			set
			{
				this._alisigntype = value;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00008643 File Offset: 0x00007643
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x0000863A File Offset: 0x0000763A
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x00008654 File Offset: 0x00007654
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x0000864B File Offset: 0x0000764B
		public int? MaxSendCount
		{
			get
			{
				return this._maxsendcount;
			}
			set
			{
				this._maxsendcount = value;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x0000865C File Offset: 0x0000765C
		// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00008664 File Offset: 0x00007664
		public string SignName
		{
			get
			{
				return this._signName;
			}
			set
			{
				this._signName = value;
			}
		}

		// Token: 0x040005D2 RID: 1490
		private Guid _id;

		// Token: 0x040005D3 RID: 1491
		private int? _columnid;

		// Token: 0x040005D4 RID: 1492
		private string _columnpath;

		// Token: 0x040005D5 RID: 1493
		private Guid _userid;

		// Token: 0x040005D6 RID: 1494
		private DateTime? _createtime;

		// Token: 0x040005D7 RID: 1495
		private string _apiinterfaceg;

		// Token: 0x040005D8 RID: 1496
		private string _account;

		// Token: 0x040005D9 RID: 1497
		private string _password;

		// Token: 0x040005DA RID: 1498
		private string _alipay;

		// Token: 0x040005DB RID: 1499
		private string _aliservice;

		// Token: 0x040005DC RID: 1500
		private string _alipartner;

		// Token: 0x040005DD RID: 1501
		private int? _alisigntype;

		// Token: 0x040005DE RID: 1502
		private bool _isenable;

		// Token: 0x040005DF RID: 1503
		private int? _maxsendcount;

		// Token: 0x040005E0 RID: 1504
		private string _signName;
	}
}
