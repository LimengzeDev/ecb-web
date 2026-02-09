using System;

namespace YunEdu.Model
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class OAuth_WebSites
	{
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x000072FA File Offset: 0x000062FA
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x000072F1 File Offset: 0x000062F1
		public int WebSiteID
		{
			get
			{
				return this._websiteid;
			}
			set
			{
				this._websiteid = value;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0000730B File Offset: 0x0000630B
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x00007302 File Offset: 0x00006302
		public Guid ConfigID
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0000731C File Offset: 0x0000631C
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00007313 File Offset: 0x00006313
		public string AppKey
		{
			get
			{
				return this._appkey;
			}
			set
			{
				this._appkey = value;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0000732D File Offset: 0x0000632D
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x00007324 File Offset: 0x00006324
		public string AppSecret
		{
			get
			{
				return this._appsecret;
			}
			set
			{
				this._appsecret = value;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0000733E File Offset: 0x0000633E
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x00007335 File Offset: 0x00006335
		public string SiteName
		{
			get
			{
				return this._sitename;
			}
			set
			{
				this._sitename = value;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0000734F File Offset: 0x0000634F
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00007346 File Offset: 0x00006346
		public Guid ApplicationID
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00007360 File Offset: 0x00006360
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00007357 File Offset: 0x00006357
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

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00007371 File Offset: 0x00006371
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00007368 File Offset: 0x00006368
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

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00007382 File Offset: 0x00006382
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00007379 File Offset: 0x00006379
		public string SiteDomain
		{
			get
			{
				return this._sitedomain;
			}
			set
			{
				this._sitedomain = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00007393 File Offset: 0x00006393
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x0000738A File Offset: 0x0000638A
		public string LogOutUrl
		{
			get
			{
				return this._logouturl;
			}
			set
			{
				this._logouturl = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x000073A4 File Offset: 0x000063A4
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0000739B File Offset: 0x0000639B
		public bool IsUsed
		{
			get
			{
				return this._isused;
			}
			set
			{
				this._isused = value;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x000073B5 File Offset: 0x000063B5
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x000073AC File Offset: 0x000063AC
		public string SiteType
		{
			get
			{
				return this._sitetype;
			}
			set
			{
				this._sitetype = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x000073C6 File Offset: 0x000063C6
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x000073BD File Offset: 0x000063BD
		public string SiteImg
		{
			get
			{
				return this._siteimg;
			}
			set
			{
				this._siteimg = value;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x000073D7 File Offset: 0x000063D7
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x000073CE File Offset: 0x000063CE
		public string SiteSummary
		{
			get
			{
				return this._sitesummary;
			}
			set
			{
				this._sitesummary = value;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x000073E8 File Offset: 0x000063E8
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x000073DF File Offset: 0x000063DF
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

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x000073F9 File Offset: 0x000063F9
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x000073F0 File Offset: 0x000063F0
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

		// Token: 0x040004C5 RID: 1221
		private int _websiteid;

		// Token: 0x040004C6 RID: 1222
		private Guid _configid;

		// Token: 0x040004C7 RID: 1223
		private string _appkey;

		// Token: 0x040004C8 RID: 1224
		private string _appsecret;

		// Token: 0x040004C9 RID: 1225
		private string _sitename;

		// Token: 0x040004CA RID: 1226
		private Guid _applicationid;

		// Token: 0x040004CB RID: 1227
		private DateTime? _createtime = new DateTime?(DateTime.Now);

		// Token: 0x040004CC RID: 1228
		private Guid _createuser;

		// Token: 0x040004CD RID: 1229
		private string _sitedomain;

		// Token: 0x040004CE RID: 1230
		private string _logouturl;

		// Token: 0x040004CF RID: 1231
		private bool _isused;

		// Token: 0x040004D0 RID: 1232
		private string _sitetype;

		// Token: 0x040004D1 RID: 1233
		private string _siteimg;

		// Token: 0x040004D2 RID: 1234
		private string _sitesummary;

		// Token: 0x040004D3 RID: 1235
		private DateTime? _updatetime;

		// Token: 0x040004D4 RID: 1236
		private Guid _updateuser;
	}
}
