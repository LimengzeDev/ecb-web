using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Routing;
using System.Web.Routing;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x0200001C RID: 28
	internal class HttpWebRoute : Route
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00004D5F File Offset: 0x00002F5F
		public HttpWebRoute(string url, RouteValueDictionary defaults, RouteValueDictionary constraints, RouteValueDictionary dataTokens, IRouteHandler routeHandler, IHttpRoute httpRoute) : base(url, defaults, constraints, dataTokens, routeHandler)
		{
			if (httpRoute == null)
			{
				throw Error.ArgumentNull("httpRoute");
			}
			this.HttpRoute = httpRoute;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004D85 File Offset: 0x00002F85
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004D8D File Offset: 0x00002F8D
		public IHttpRoute HttpRoute { get; private set; }

		// Token: 0x060000B9 RID: 185 RVA: 0x00004D98 File Offset: 0x00002F98
		protected override bool ProcessConstraint(HttpContextBase httpContext, object constraint, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
		{
			IHttpRouteConstraint httpRouteConstraint = constraint as IHttpRouteConstraint;
			if (httpRouteConstraint != null)
			{
				HttpRequestMessage httpRequestMessage = httpContext.GetHttpRequestMessage();
				if (httpRequestMessage == null)
				{
					httpRequestMessage = HttpControllerHandler.ConvertRequest(httpContext);
					httpContext.SetHttpRequestMessage(httpRequestMessage);
				}
				return httpRouteConstraint.Match(httpRequestMessage, this.HttpRoute, parameterName, values, HttpWebRoute.ConvertRouteDirection(routeDirection));
			}
			return base.ProcessConstraint(httpContext, constraint, parameterName, values, routeDirection);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004DEC File Offset: 0x00002FEC
		public override VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values)
		{
			if (!values.ContainsKey("httproute"))
			{
				return null;
			}
			RouteValueDictionary routeDictionaryWithoutHttpRouteKey = HttpWebRoute.GetRouteDictionaryWithoutHttpRouteKey(values);
			return base.GetVirtualPath(requestContext, routeDictionaryWithoutHttpRouteKey);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004E18 File Offset: 0x00003018
		private static RouteValueDictionary GetRouteDictionaryWithoutHttpRouteKey(IDictionary<string, object> routeValues)
		{
			RouteValueDictionary routeValueDictionary = new RouteValueDictionary();
			foreach (KeyValuePair<string, object> keyValuePair in routeValues)
			{
				if (!string.Equals(keyValuePair.Key, "httproute", StringComparison.OrdinalIgnoreCase))
				{
					routeValueDictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			return routeValueDictionary;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004E88 File Offset: 0x00003088
		private static HttpRouteDirection ConvertRouteDirection(RouteDirection routeDirection)
		{
			if (routeDirection == RouteDirection.IncomingRequest)
			{
				return HttpRouteDirection.UriResolution;
			}
			if (routeDirection == RouteDirection.UrlGeneration)
			{
				return HttpRouteDirection.UriGeneration;
			}
			throw Error.InvalidEnumArgument("routeDirection", (int)routeDirection, typeof(RouteDirection));
		}

		// Token: 0x04000020 RID: 32
		internal const string HttpRouteKey = "httproute";
	}
}
