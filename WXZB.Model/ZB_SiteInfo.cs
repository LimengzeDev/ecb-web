using System;

namespace WXZB.Model
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class ZB_SiteInfo
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00004C68 File Offset: 0x00002E68
		// (set) Token: 0x0600027F RID: 639 RVA: 0x00004C5B File Offset: 0x00002E5B
		public int Id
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

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00004C8C File Offset: 0x00002E8C
		// (set) Token: 0x06000281 RID: 641 RVA: 0x00004C80 File Offset: 0x00002E80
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

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00004CB0 File Offset: 0x00002EB0
		// (set) Token: 0x06000283 RID: 643 RVA: 0x00004CA4 File Offset: 0x00002EA4
		public int? ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00004CD4 File Offset: 0x00002ED4
		// (set) Token: 0x06000285 RID: 645 RVA: 0x00004CC8 File Offset: 0x00002EC8
		public string SitePath
		{
			get
			{
				return this._sitepath;
			}
			set
			{
				this._sitepath = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00004CF8 File Offset: 0x00002EF8
		// (set) Token: 0x06000287 RID: 647 RVA: 0x00004CEC File Offset: 0x00002EEC
		public int? SiteDepth
		{
			get
			{
				return this._sitedepth;
			}
			set
			{
				this._sitedepth = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00004D1C File Offset: 0x00002F1C
		// (set) Token: 0x06000289 RID: 649 RVA: 0x00004D10 File Offset: 0x00002F10
		public int? SiteOrder
		{
			get
			{
				return this._siteorder;
			}
			set
			{
				this._siteorder = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600028C RID: 652 RVA: 0x00004D40 File Offset: 0x00002F40
		// (set) Token: 0x0600028B RID: 651 RVA: 0x00004D34 File Offset: 0x00002F34
		public string SiteDesc
		{
			get
			{
				return this._sitedesc;
			}
			set
			{
				this._sitedesc = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00004D64 File Offset: 0x00002F64
		// (set) Token: 0x0600028D RID: 653 RVA: 0x00004D58 File Offset: 0x00002F58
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

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00004D88 File Offset: 0x00002F88
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00004D7C File Offset: 0x00002F7C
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

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00004DAC File Offset: 0x00002FAC
		// (set) Token: 0x06000291 RID: 657 RVA: 0x00004DA0 File Offset: 0x00002FA0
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

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00004DD0 File Offset: 0x00002FD0
		// (set) Token: 0x06000293 RID: 659 RVA: 0x00004DC4 File Offset: 0x00002FC4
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

		// Token: 0x04000136 RID: 310
		private int _id;

		// Token: 0x04000137 RID: 311
		private string _sitename;

		// Token: 0x04000138 RID: 312
		private int? _parentid;

		// Token: 0x04000139 RID: 313
		private string _sitepath;

		// Token: 0x0400013A RID: 314
		private int? _sitedepth;

		// Token: 0x0400013B RID: 315
		private int? _siteorder;

		// Token: 0x0400013C RID: 316
		private string _sitedesc;

		// Token: 0x0400013D RID: 317
		private string _columnpath;

		// Token: 0x0400013E RID: 318
		private int? _columnid;

		// Token: 0x0400013F RID: 319
		private DateTime? _createtime;

		// Token: 0x04000140 RID: 320
		private Guid _createuser;
	}
}
