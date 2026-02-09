using System;
using System.Collections.Generic;
using System.Web.Http.Routing;
using System.Web.Routing;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x0200001B RID: 27
	internal static class HttpRouteExtensions
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00004CF0 File Offset: 0x00002EF0
		public static Route ToRoute(this IHttpRoute httpRoute)
		{
			if (httpRoute == null)
			{
				throw Error.ArgumentNull("httpRoute");
			}
			HostedHttpRoute hostedHttpRoute = httpRoute as HostedHttpRoute;
			if (hostedHttpRoute != null)
			{
				return hostedHttpRoute.OriginalRoute;
			}
			return new HttpWebRoute(httpRoute.RouteTemplate, HttpRouteExtensions.MakeRouteValueDictionary(httpRoute.Defaults), HttpRouteExtensions.MakeRouteValueDictionary(httpRoute.Constraints), HttpRouteExtensions.MakeRouteValueDictionary(httpRoute.DataTokens), HttpControllerRouteHandler.Instance, httpRoute);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004D4E File Offset: 0x00002F4E
		private static RouteValueDictionary MakeRouteValueDictionary(IDictionary<string, object> dictionary)
		{
			if (dictionary != null)
			{
				return new RouteValueDictionary(dictionary);
			}
			return new RouteValueDictionary();
		}
	}
}
