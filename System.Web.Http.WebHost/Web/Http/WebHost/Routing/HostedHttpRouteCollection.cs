using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Hosting;
using System.Web.Http.Routing;
using System.Web.Http.WebHost.Properties;
using System.Web.Routing;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x02000015 RID: 21
	internal class HostedHttpRouteCollection : HttpRouteCollection
	{
		// Token: 0x06000083 RID: 131 RVA: 0x0000461C File Offset: 0x0000281C
		public HostedHttpRouteCollection(RouteCollection routeCollection)
		{
			if (routeCollection == null)
			{
				throw Error.ArgumentNull("routeCollection");
			}
			this._routeCollection = routeCollection;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00004639 File Offset: 0x00002839
		public override string VirtualPathRoot
		{
			get
			{
				return HostingEnvironment.ApplicationVirtualPath;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00004640 File Offset: 0x00002840
		public override int Count
		{
			get
			{
				return this._routeCollection.Count;
			}
		}

		// Token: 0x17000014 RID: 20
		public override IHttpRoute this[string name]
		{
			get
			{
				HttpWebRoute httpWebRoute = this._routeCollection[name] as HttpWebRoute;
				if (httpWebRoute != null)
				{
					return httpWebRoute.HttpRoute;
				}
				throw Error.KeyNotFound();
			}
		}

		// Token: 0x17000015 RID: 21
		public override IHttpRoute this[int index]
		{
			get
			{
				HttpWebRoute httpWebRoute = this._routeCollection[index] as HttpWebRoute;
				if (httpWebRoute != null)
				{
					return httpWebRoute.HttpRoute;
				}
				throw Error.ArgumentOutOfRange("index", index, SRResources.RouteCollectionOutOfRange, new object[0]);
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000046C4 File Offset: 0x000028C4
		public override IHttpRouteData GetRouteData(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			HttpContextBase httpContext;
			if (!request.Properties.TryGetValue(HttpControllerHandler.HttpContextBaseKey, out httpContext))
			{
				httpContext = new HttpRequestMessageContextWrapper(this.VirtualPathRoot, request);
			}
			RouteData routeData = this._routeCollection.GetRouteData(httpContext);
			if (routeData != null)
			{
				return new HostedHttpRouteData(routeData);
			}
			return null;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004718 File Offset: 0x00002918
		public override IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, string name, IDictionary<string, object> values)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			HttpContextBase httpContext;
			if (!request.Properties.TryGetValue(HttpControllerHandler.HttpContextBaseKey, out httpContext))
			{
				httpContext = new HttpRequestMessageContextWrapper(this.VirtualPathRoot, request);
			}
			IHttpRouteData routeData = request.GetRouteData();
			if (routeData == null)
			{
				return null;
			}
			RequestContext requestContext = new RequestContext(httpContext, routeData.ToRouteData());
			RouteValueDictionary routeValueDictionary = (values != null) ? new RouteValueDictionary(values) : new RouteValueDictionary();
			VirtualPathData virtualPathData = this._routeCollection.GetVirtualPath(requestContext, name, routeValueDictionary);
			if (virtualPathData != null)
			{
				if (!(virtualPathData.Route is HttpWebRoute) && routeValueDictionary.Remove("httproute"))
				{
					VirtualPathData virtualPath = this._routeCollection.GetVirtualPath(requestContext, name, routeValueDictionary);
					if (virtualPath != null)
					{
						virtualPathData = virtualPath;
					}
				}
				return new HostedHttpVirtualPathData(virtualPathData, routeData.Route);
			}
			return null;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000047D4 File Offset: 0x000029D4
		public override IHttpRoute CreateRoute(string uriTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens, HttpMessageHandler handler)
		{
			return new HostedHttpRoute(uriTemplate, defaults, constraints, dataTokens, handler);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000047E2 File Offset: 0x000029E2
		public override void Add(string name, IHttpRoute route)
		{
			this._routeCollection.Add(name, route.ToRoute());
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000047F6 File Offset: 0x000029F6
		public override void Clear()
		{
			this._routeCollection.Clear();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004804 File Offset: 0x00002A04
		public override bool Contains(IHttpRoute item)
		{
			foreach (RouteBase routeBase in this._routeCollection)
			{
				HttpWebRoute httpWebRoute = routeBase as HttpWebRoute;
				if (httpWebRoute != null && httpWebRoute.HttpRoute == item)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004864 File Offset: 0x00002A64
		public override bool ContainsKey(string name)
		{
			return this._routeCollection[name] != null;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004878 File Offset: 0x00002A78
		public override void CopyTo(IHttpRoute[] array, int arrayIndex)
		{
			throw HostedHttpRouteCollection.NotSupportedByHostedRouteCollection();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000487F File Offset: 0x00002A7F
		public override void CopyTo(KeyValuePair<string, IHttpRoute>[] array, int arrayIndex)
		{
			throw HostedHttpRouteCollection.NotSupportedByRouteCollection();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004886 File Offset: 0x00002A86
		public override void Insert(int index, string name, IHttpRoute value)
		{
			throw HostedHttpRouteCollection.NotSupportedByRouteCollection();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000488D File Offset: 0x00002A8D
		public override bool Remove(string name)
		{
			throw HostedHttpRouteCollection.NotSupportedByRouteCollection();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000489C File Offset: 0x00002A9C
		public override IEnumerator<IHttpRoute> GetEnumerator()
		{
			return (from httpWebRoute in this._routeCollection.OfType<HttpWebRoute>()
			select httpWebRoute.HttpRoute).GetEnumerator();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000048D0 File Offset: 0x00002AD0
		public override bool TryGetValue(string name, out IHttpRoute route)
		{
			HttpWebRoute httpWebRoute = this._routeCollection[name] as HttpWebRoute;
			if (httpWebRoute != null)
			{
				route = httpWebRoute.HttpRoute;
				return true;
			}
			route = null;
			return false;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004900 File Offset: 0x00002B00
		private static NotSupportedException NotSupportedByRouteCollection()
		{
			return Error.NotSupported(SRResources.RouteCollectionNotSupported, new object[]
			{
				typeof(HostedHttpRouteCollection).Name
			});
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004934 File Offset: 0x00002B34
		private static NotSupportedException NotSupportedByHostedRouteCollection()
		{
			return Error.NotSupported(SRResources.RouteCollectionUseDirectly, new object[]
			{
				typeof(RouteCollection).Name
			});
		}

		// Token: 0x04000014 RID: 20
		private readonly RouteCollection _routeCollection;
	}
}
