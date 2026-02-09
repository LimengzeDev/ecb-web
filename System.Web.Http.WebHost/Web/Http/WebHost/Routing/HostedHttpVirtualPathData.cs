using System;
using System.Web.Http.Routing;
using System.Web.Routing;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x02000018 RID: 24
	internal class HostedHttpVirtualPathData : IHttpVirtualPathData
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x00004B5D File Offset: 0x00002D5D
		public HostedHttpVirtualPathData(VirtualPathData virtualPath, IHttpRoute httpRoute)
		{
			if (virtualPath == null)
			{
				throw Error.ArgumentNull("route");
			}
			this._virtualPath = virtualPath;
			this.Route = httpRoute;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004B81 File Offset: 0x00002D81
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00004B89 File Offset: 0x00002D89
		public IHttpRoute Route { get; private set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004B92 File Offset: 0x00002D92
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00004B9F File Offset: 0x00002D9F
		public string VirtualPath
		{
			get
			{
				return this._virtualPath.VirtualPath;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._virtualPath.VirtualPath = value;
			}
		}

		// Token: 0x0400001A RID: 26
		private readonly VirtualPathData _virtualPath;
	}
}
