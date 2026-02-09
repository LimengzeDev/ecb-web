using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing
{
	// Token: 0x02000084 RID: 132
	public class UrlHelper
	{
		// Token: 0x060002BC RID: 700 RVA: 0x0000BA72 File Offset: 0x00009C72
		public UrlHelper(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			this.Request = request;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000BA8F File Offset: 0x00009C8F
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0000BA97 File Offset: 0x00009C97
		public HttpRequestMessage Request
		{
			get
			{
				return this._request;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._request = value;
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000BAA9 File Offset: 0x00009CA9
		public string Route(string routeName, object routeValues)
		{
			return UrlHelper.GetHttpRouteHelper(this.Request, routeName, routeValues);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000BAB8 File Offset: 0x00009CB8
		public string Route(string routeName, IDictionary<string, object> routeValues)
		{
			return UrlHelper.GetHttpRouteHelper(this.Request, routeName, routeValues);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000BAC8 File Offset: 0x00009CC8
		public string Link(string routeName, object routeValues)
		{
			string text = this.Route(routeName, routeValues);
			if (!string.IsNullOrEmpty(text))
			{
				text = new Uri(this.Request.RequestUri, text).AbsoluteUri;
			}
			return text;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000BB00 File Offset: 0x00009D00
		public string Link(string routeName, IDictionary<string, object> routeValues)
		{
			string text = this.Route(routeName, routeValues);
			if (!string.IsNullOrEmpty(text))
			{
				text = new Uri(this.Request.RequestUri, text).AbsoluteUri;
			}
			return text;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000BB38 File Offset: 0x00009D38
		private static string GetHttpRouteHelper(HttpRequestMessage request, string routeName, object routeValues)
		{
			HttpRouteValueDictionary routeValues2 = new HttpRouteValueDictionary(routeValues);
			return UrlHelper.GetHttpRouteHelper(request, routeName, routeValues2);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000BB54 File Offset: 0x00009D54
		private static string GetHttpRouteHelper(HttpRequestMessage request, string routeName, IDictionary<string, object> routeValues)
		{
			if (routeValues == null)
			{
				routeValues = new HttpRouteValueDictionary();
				routeValues.Add("httproute", true);
			}
			else
			{
				routeValues = new HttpRouteValueDictionary(routeValues);
				if (!routeValues.ContainsKey("httproute"))
				{
					routeValues.Add("httproute", true);
				}
			}
			HttpConfiguration configuration = request.GetConfiguration();
			if (configuration == null)
			{
				throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoConfiguration, new object[0]);
			}
			HttpRouteCollection routes = configuration.Routes;
			IDictionary<string, object> values = routeValues;
			IHttpVirtualPathData virtualPath = routes.GetVirtualPath(request, routeName, values);
			if (virtualPath == null)
			{
				return null;
			}
			return virtualPath.VirtualPath;
		}

		// Token: 0x040000C3 RID: 195
		private HttpRequestMessage _request;
	}
}
