using System;
using System.Web.Http.Routing;
using System.Web.Routing;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x0200001A RID: 26
	internal static class HttpRouteDataExtensions
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00004CAC File Offset: 0x00002EAC
		public static RouteData ToRouteData(this IHttpRouteData httpRouteData)
		{
			if (httpRouteData == null)
			{
				throw Error.ArgumentNull("httpRouteData");
			}
			HostedHttpRouteData hostedHttpRouteData = httpRouteData as HostedHttpRouteData;
			if (hostedHttpRouteData != null)
			{
				return hostedHttpRouteData.OriginalRouteData;
			}
			Route route = httpRouteData.Route.ToRoute();
			return new RouteData(route, HttpControllerRouteHandler.Instance);
		}
	}
}
