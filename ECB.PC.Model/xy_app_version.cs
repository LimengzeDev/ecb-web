using System;

namespace ECB.PC.Model
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class xy_app_version
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00008C70 File Offset: 0x00006E70
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00008C64 File Offset: 0x00006E64
		public Guid id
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00008C94 File Offset: 0x00006E94
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00008C88 File Offset: 0x00006E88
		public string client
		{
			get
			{
				return this._client;
			}
			set
			{
				this._client = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00008CB8 File Offset: 0x00006EB8
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00008CAC File Offset: 0x00006EAC
		public string appid
		{
			get
			{
				return this._appid;
			}
			set
			{
				this._appid = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00008CDC File Offset: 0x00006EDC
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00008CD0 File Offset: 0x00006ED0
		public string version
		{
			get
			{
				return this._version;
			}
			set
			{
				this._version = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00008D00 File Offset: 0x00006F00
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00008CF4 File Offset: 0x00006EF4
		public string title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00008D24 File Offset: 0x00006F24
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00008D18 File Offset: 0x00006F18
		public string note
		{
			get
			{
				return this._note;
			}
			set
			{
				this._note = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00008D48 File Offset: 0x00006F48
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x00008D3C File Offset: 0x00006F3C
		public string url
		{
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00008D6C File Offset: 0x00006F6C
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00008D60 File Offset: 0x00006F60
		public DateTime? releaseTime
		{
			get
			{
				return this._releasetime;
			}
			set
			{
				this._releasetime = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00008D90 File Offset: 0x00006F90
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x00008D84 File Offset: 0x00006F84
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

		// Token: 0x04000312 RID: 786
		private Guid _id;

		// Token: 0x04000313 RID: 787
		private string _client;

		// Token: 0x04000314 RID: 788
		private string _appid;

		// Token: 0x04000315 RID: 789
		private string _version;

		// Token: 0x04000316 RID: 790
		private string _title;

		// Token: 0x04000317 RID: 791
		private string _note;

		// Token: 0x04000318 RID: 792
		private string _url;

		// Token: 0x04000319 RID: 793
		private DateTime? _releasetime;

		// Token: 0x0400031A RID: 794
		private string _columnpath;
	}
}
