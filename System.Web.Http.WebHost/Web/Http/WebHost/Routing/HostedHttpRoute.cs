using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Routing;
using System.Web.Routing;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x02000016 RID: 22
	internal class HostedHttpRoute : IHttpRoute
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00004968 File Offset: 0x00002B68
		public HostedHttpRoute(string uriTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens, HttpMessageHandler handler)
		{
			RouteValueDictionary defaults2 = (defaults != null) ? new RouteValueDictionary(defaults) : null;
			RouteValueDictionary constraints2 = (constraints != null) ? new RouteValueDictionary(constraints) : null;
			RouteValueDictionary dataTokens2 = (dataTokens != null) ? new RouteValueDictionary(dataTokens) : null;
			this.OriginalRoute = new HttpWebRoute(uriTemplate, defaults2, constraints2, dataTokens2, HttpControllerRouteHandler.Instance, this);
			this.Handler = handler;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000049C1 File Offset: 0x00002BC1
		public string RouteTemplate
		{
			get
			{
				return this.OriginalRoute.Url;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000049CE File Offset: 0x00002BCE
		public IDictionary<string, object> Defaults
		{
			get
			{
				return this.OriginalRoute.Defaults;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000049DB File Offset: 0x00002BDB
		public IDictionary<string, object> Constraints
		{
			get
			{
				return this.OriginalRoute.Constraints;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000049E8 File Offset: 0x00002BE8
		public IDictionary<string, object> DataTokens
		{
			get
			{
				return this.OriginalRoute.DataTokens;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000049F5 File Offset: 0x00002BF5
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000049FD File Offset: 0x00002BFD
		public HttpMessageHandler Handler { get; private set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00004A06 File Offset: 0x00002C06
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00004A0E File Offset: 0x00002C0E
		internal Route OriginalRoute { get; private set; }

		// Token: 0x060000A1 RID: 161 RVA: 0x00004A18 File Offset: 0x00002C18
		public IHttpRouteData GetRouteData(string rootVirtualPath, HttpRequestMessage request)
		{
			if (rootVirtualPath == null)
			{
				throw Error.ArgumentNull("rootVirtualPath");
			}
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			HttpContextBase httpContext;
			if (!request.Properties.TryGetValue(HttpControllerHandler.HttpContextBaseKey, out httpContext))
			{
				httpContext = new HttpRequestMessageContextWrapper(rootVirtualPath, request);
			}
			RouteData routeData = this.OriginalRoute.GetRouteData(httpContext);
			if (routeData != null)
			{
				return new HostedHttpRouteData(routeData);
			}
			return null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004A78 File Offset: 0x00002C78
		public IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			HttpContextBase httpContext;
			if (request.Properties.TryGetValue(HttpControllerHandler.HttpContextBaseKey, out httpContext))
			{
				HostedHttpRouteData hostedHttpRouteData = request.GetRouteData() as HostedHttpRouteData;
				if (hostedHttpRouteData != null)
				{
					RequestContext requestContext = new RequestContext(httpContext, hostedHttpRouteData.OriginalRouteData);
					VirtualPathData virtualPath = this.OriginalRoute.GetVirtualPath(requestContext, new RouteValueDictionary(values));
					if (virtualPath != null)
					{
						return new HostedHttpVirtualPathData(virtualPath, hostedHttpRouteData.Route);
					}
				}
			}
			return null;
		}
	}
}
