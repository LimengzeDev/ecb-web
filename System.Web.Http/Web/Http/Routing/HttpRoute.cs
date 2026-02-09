using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing
{
	// Token: 0x02000075 RID: 117
	public class HttpRoute : IHttpRoute
	{
		// Token: 0x06000277 RID: 631 RVA: 0x0000AC08 File Offset: 0x00008E08
		public HttpRoute()
		{
			string routeTemplate = null;
			HttpRouteValueDictionary defaults = null;
			HttpRouteValueDictionary constraints = null;
			HttpRouteValueDictionary dataTokens = null;
			HttpMessageHandler handler = null;
			this..ctor(routeTemplate, defaults, constraints, dataTokens, handler);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000AC2C File Offset: 0x00008E2C
		public HttpRoute(string routeTemplate)
		{
			HttpRouteValueDictionary defaults = null;
			HttpRouteValueDictionary constraints = null;
			HttpRouteValueDictionary dataTokens = null;
			HttpMessageHandler handler = null;
			this..ctor(routeTemplate, defaults, constraints, dataTokens, handler);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000AC4C File Offset: 0x00008E4C
		public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults)
		{
			HttpRouteValueDictionary constraints = null;
			HttpRouteValueDictionary dataTokens = null;
			HttpMessageHandler handler = null;
			this..ctor(routeTemplate, defaults, constraints, dataTokens, handler);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000AC6C File Offset: 0x00008E6C
		public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints)
		{
			HttpRouteValueDictionary dataTokens = null;
			HttpMessageHandler handler = null;
			this..ctor(routeTemplate, defaults, constraints, dataTokens, handler);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000AC88 File Offset: 0x00008E88
		public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints, HttpRouteValueDictionary dataTokens)
		{
			HttpMessageHandler handler = null;
			this..ctor(routeTemplate, defaults, constraints, dataTokens, handler);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000ACA4 File Offset: 0x00008EA4
		public HttpRoute(string routeTemplate, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints, HttpRouteValueDictionary dataTokens, HttpMessageHandler handler)
		{
			this._routeTemplate = (string.IsNullOrWhiteSpace(routeTemplate) ? string.Empty : routeTemplate);
			this._defaults = (defaults ?? new HttpRouteValueDictionary());
			this._constraints = (constraints ?? new HttpRouteValueDictionary());
			this._dataTokens = (dataTokens ?? new HttpRouteValueDictionary());
			this.Handler = handler;
			this._parsedRoute = HttpRouteParser.Parse(this.RouteTemplate);
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000AD17 File Offset: 0x00008F17
		public IDictionary<string, object> Defaults
		{
			get
			{
				return this._defaults;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000AD1F File Offset: 0x00008F1F
		public IDictionary<string, object> Constraints
		{
			get
			{
				return this._constraints;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000AD27 File Offset: 0x00008F27
		public IDictionary<string, object> DataTokens
		{
			get
			{
				return this._dataTokens;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000AD2F File Offset: 0x00008F2F
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000AD37 File Offset: 0x00008F37
		public HttpMessageHandler Handler { get; private set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000AD40 File Offset: 0x00008F40
		public string RouteTemplate
		{
			get
			{
				return this._routeTemplate;
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000AD48 File Offset: 0x00008F48
		public virtual IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request)
		{
			if (virtualPathRoot == null)
			{
				throw Error.ArgumentNull("virtualPathRoot");
			}
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			string absolutePath = request.RequestUri.AbsolutePath;
			if (!absolutePath.StartsWith(virtualPathRoot, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			int length = virtualPathRoot.Length;
			string str;
			if (absolutePath.Length > length && absolutePath[length] == '/')
			{
				str = absolutePath.Substring(length + 1);
			}
			else
			{
				str = absolutePath.Substring(length);
			}
			string virtualPath = UriQueryUtility.UrlDecode(str);
			HttpRouteValueDictionary httpRouteValueDictionary = this._parsedRoute.Match(virtualPath, this._defaults);
			if (httpRouteValueDictionary == null)
			{
				return null;
			}
			if (!this.ProcessConstraints(request, httpRouteValueDictionary, HttpRouteDirection.UriResolution))
			{
				return null;
			}
			return new HttpRouteData(this, httpRouteValueDictionary);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000ADF4 File Offset: 0x00008FF4
		public virtual IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (values != null && !values.Keys.Contains("httproute", StringComparer.OrdinalIgnoreCase))
			{
				return null;
			}
			IDictionary<string, object> routeDictionaryWithoutHttpRouteKey = HttpRoute.GetRouteDictionaryWithoutHttpRouteKey(values);
			IHttpRouteData routeData = request.GetRouteData();
			if (routeData == null)
			{
				return null;
			}
			BoundRouteTemplate boundRouteTemplate = this._parsedRoute.Bind(routeData.Values, routeDictionaryWithoutHttpRouteKey, this._defaults, this._constraints);
			if (boundRouteTemplate == null)
			{
				return null;
			}
			if (!this.ProcessConstraints(request, boundRouteTemplate.Values, HttpRouteDirection.UriGeneration))
			{
				return null;
			}
			return new HttpVirtualPathData(this, boundRouteTemplate.BoundTemplate);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000AE80 File Offset: 0x00009080
		private static IDictionary<string, object> GetRouteDictionaryWithoutHttpRouteKey(IDictionary<string, object> routeValues)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (routeValues != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in routeValues)
				{
					if (!string.Equals(keyValuePair.Key, "httproute", StringComparison.OrdinalIgnoreCase))
					{
						dictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000AEF4 File Offset: 0x000090F4
		protected virtual bool ProcessConstraint(HttpRequestMessage request, object constraint, string parameterName, HttpRouteValueDictionary values, HttpRouteDirection routeDirection)
		{
			IHttpRouteConstraint httpRouteConstraint = constraint as IHttpRouteConstraint;
			if (httpRouteConstraint != null)
			{
				return httpRouteConstraint.Match(request, this, parameterName, values, routeDirection);
			}
			string text = constraint as string;
			if (text == null)
			{
				throw Error.InvalidOperation(SRResources.Route_ValidationMustBeStringOrCustomConstraint, new object[]
				{
					parameterName,
					this.RouteTemplate,
					typeof(IHttpRouteConstraint).Name
				});
			}
			object value;
			values.TryGetValue(parameterName, out value);
			string input = Convert.ToString(value, CultureInfo.InvariantCulture);
			string pattern = "^(" + text + ")$";
			return Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000AF90 File Offset: 0x00009190
		private bool ProcessConstraints(HttpRequestMessage request, HttpRouteValueDictionary values, HttpRouteDirection routeDirection)
		{
			if (this.Constraints != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this.Constraints)
				{
					if (!this.ProcessConstraint(request, keyValuePair.Value, keyValuePair.Key, values, routeDirection))
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x040000AC RID: 172
		internal const string HttpRouteKey = "httproute";

		// Token: 0x040000AD RID: 173
		private const string HttpMethodParameterName = "httpMethod";

		// Token: 0x040000AE RID: 174
		private string _routeTemplate;

		// Token: 0x040000AF RID: 175
		private HttpParsedRoute _parsedRoute;

		// Token: 0x040000B0 RID: 176
		private HttpRouteValueDictionary _defaults;

		// Token: 0x040000B1 RID: 177
		private HttpRouteValueDictionary _constraints;

		// Token: 0x040000B2 RID: 178
		private HttpRouteValueDictionary _dataTokens;
	}
}
