using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	// Token: 0x02000149 RID: 329
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class RouteBase
	{
		// Token: 0x06001336 RID: 4918
		public abstract RouteData GetRouteData(HttpContextBase httpContext);

		// Token: 0x06001337 RID: 4919
		public abstract VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values);

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x00037B0C File Offset: 0x00035D0C
		// (set) Token: 0x06001339 RID: 4921 RVA: 0x00037B14 File Offset: 0x00035D14
		public bool RouteExistingFiles
		{
			get
			{
				return this._routeExistingFiles;
			}
			set
			{
				this._routeExistingFiles = value;
			}
		}

		// Token: 0x040014D0 RID: 5328
		private bool _routeExistingFiles = true;
	}
}
