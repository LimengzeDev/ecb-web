using System;

namespace YunEdu.Model
{
	// Token: 0x0200008F RID: 143
	[Serializable]
	public class Train_Sites
	{
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x0000A895 File Offset: 0x00009895
		// (set) Token: 0x06000FFE RID: 4094 RVA: 0x0000A89D File Offset: 0x0000989D
		public string QualifiedLevel { get; set; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0000A8A6 File Offset: 0x000098A6
		// (set) Token: 0x06001000 RID: 4096 RVA: 0x0000A8AE File Offset: 0x000098AE
		public bool IsTeaching { get; set; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0000A8C0 File Offset: 0x000098C0
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x0000A8B7 File Offset: 0x000098B7
		public Guid TrainSiteId
		{
			get
			{
				return this._trainsiteid;
			}
			set
			{
				this._trainsiteid = value;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x0000A8D1 File Offset: 0x000098D1
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x0000A8C8 File Offset: 0x000098C8
		public Guid ChargeUserId
		{
			get
			{
				return this._chargeuserid;
			}
			set
			{
				this._chargeuserid = value;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x0000A8E2 File Offset: 0x000098E2
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x0000A8D9 File Offset: 0x000098D9
		public string SiteTitle
		{
			get
			{
				return this._sitetitle;
			}
			set
			{
				this._sitetitle = value;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x0000A8F3 File Offset: 0x000098F3
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x0000A8EA File Offset: 0x000098EA
		public string SiteUrl
		{
			get
			{
				return this._siteurl;
			}
			set
			{
				this._siteurl = value;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x0000A904 File Offset: 0x00009904
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x0000A8FB File Offset: 0x000098FB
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

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x0000A915 File Offset: 0x00009915
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x0000A90C File Offset: 0x0000990C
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

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0000A926 File Offset: 0x00009926
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x0000A91D File Offset: 0x0000991D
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

		// Token: 0x040007CC RID: 1996
		private Guid _trainsiteid;

		// Token: 0x040007CD RID: 1997
		private Guid _chargeuserid;

		// Token: 0x040007CE RID: 1998
		private string _sitetitle;

		// Token: 0x040007CF RID: 1999
		private string _siteurl;

		// Token: 0x040007D0 RID: 2000
		private int? _columnid;

		// Token: 0x040007D1 RID: 2001
		private string _columnpath;

		// Token: 0x040007D2 RID: 2002
		private DateTime? _createdate;
	}
}
