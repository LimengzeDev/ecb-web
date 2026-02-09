using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	// Token: 0x02000155 RID: 341
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class VirtualPathData
	{
		// Token: 0x060013A6 RID: 5030 RVA: 0x00038DA7 File Offset: 0x00036FA7
		public VirtualPathData(RouteBase route, string virtualPath)
		{
			this.Route = route;
			this.VirtualPath = virtualPath;
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x00038DC8 File Offset: 0x00036FC8
		public RouteValueDictionary DataTokens
		{
			get
			{
				return this._dataTokens;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x00038DD0 File Offset: 0x00036FD0
		// (set) Token: 0x060013A9 RID: 5033 RVA: 0x00038DD8 File Offset: 0x00036FD8
		public RouteBase Route { get; set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x00038DE1 File Offset: 0x00036FE1
		// (set) Token: 0x060013AB RID: 5035 RVA: 0x00038DF2 File Offset: 0x00036FF2
		public string VirtualPath
		{
			get
			{
				return this._virtualPath ?? string.Empty;
			}
			set
			{
				this._virtualPath = value;
			}
		}

		// Token: 0x040014E4 RID: 5348
		private string _virtualPath;

		// Token: 0x040014E5 RID: 5349
		private RouteValueDictionary _dataTokens = new RouteValueDictionary();
	}
}
