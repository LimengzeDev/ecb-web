using System;
using System.Collections.Generic;
using System.Web.Http.Routing;
using System.Web.Routing;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x02000017 RID: 23
	internal class HostedHttpRouteData : IHttpRouteData
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00004AE8 File Offset: 0x00002CE8
		public HostedHttpRouteData(RouteData routeData)
		{
			if (routeData == null)
			{
				throw Error.ArgumentNull("routeData");
			}
			this.OriginalRouteData = routeData;
			HttpWebRoute httpWebRoute = routeData.Route as HttpWebRoute;
			this.Route = ((httpWebRoute == null) ? null : httpWebRoute.HttpRoute);
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004B2E File Offset: 0x00002D2E
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00004B36 File Offset: 0x00002D36
		public IHttpRoute Route { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004B3F File Offset: 0x00002D3F
		public IDictionary<string, object> Values
		{
			get
			{
				return this.OriginalRouteData.Values;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004B4C File Offset: 0x00002D4C
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004B54 File Offset: 0x00002D54
		internal RouteData OriginalRouteData { get; private set; }
	}
}
