using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace System.Web.Routing
{
	// Token: 0x02000148 RID: 328
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class Route : RouteBase
	{
		// Token: 0x06001324 RID: 4900 RVA: 0x00037743 File Offset: 0x00035943
		public Route(string url, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.RouteHandler = routeHandler;
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x00037759 File Offset: 0x00035959
		public Route(string url, RouteValueDictionary defaults, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.Defaults = defaults;
			this.RouteHandler = routeHandler;
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x00037776 File Offset: 0x00035976
		public Route(string url, RouteValueDictionary defaults, RouteValueDictionary constraints, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.Defaults = defaults;
			this.Constraints = constraints;
			this.RouteHandler = routeHandler;
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0003779B File Offset: 0x0003599B
		public Route(string url, RouteValueDictionary defaults, RouteValueDictionary constraints, RouteValueDictionary dataTokens, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.Defaults = defaults;
			this.Constraints = constraints;
			this.DataTokens = dataTokens;
			this.RouteHandler = routeHandler;
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x000377C8 File Offset: 0x000359C8
		// (set) Token: 0x06001329 RID: 4905 RVA: 0x000377D0 File Offset: 0x000359D0
		public RouteValueDictionary Constraints { get; set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x000377D9 File Offset: 0x000359D9
		// (set) Token: 0x0600132B RID: 4907 RVA: 0x000377E1 File Offset: 0x000359E1
		public RouteValueDictionary DataTokens { get; set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x000377EA File Offset: 0x000359EA
		// (set) Token: 0x0600132D RID: 4909 RVA: 0x000377F2 File Offset: 0x000359F2
		public RouteValueDictionary Defaults { get; set; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x000377FB File Offset: 0x000359FB
		// (set) Token: 0x0600132F RID: 4911 RVA: 0x00037803 File Offset: 0x00035A03
		public IRouteHandler RouteHandler { get; set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x0003780C File Offset: 0x00035A0C
		// (set) Token: 0x06001331 RID: 4913 RVA: 0x0003781D File Offset: 0x00035A1D
		public string Url
		{
			get
			{
				return this._url ?? string.Empty;
			}
			set
			{
				this._parsedRoute = RouteParser.Parse(value);
				this._url = value;
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x00037834 File Offset: 0x00035A34
		public override RouteData GetRouteData(HttpContextBase httpContext)
		{
			string virtualPath = httpContext.Request.AppRelativeCurrentExecutionFilePath.Substring(2) + httpContext.Request.PathInfo;
			RouteValueDictionary routeValueDictionary = this._parsedRoute.Match(virtualPath, this.Defaults);
			if (routeValueDictionary == null)
			{
				return null;
			}
			RouteData routeData = new RouteData(this, this.RouteHandler);
			if (!this.ProcessConstraints(httpContext, routeValueDictionary, RouteDirection.IncomingRequest))
			{
				return null;
			}
			foreach (KeyValuePair<string, object> keyValuePair in routeValueDictionary)
			{
				routeData.Values.Add(keyValuePair.Key, keyValuePair.Value);
			}
			if (this.DataTokens != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair2 in this.DataTokens)
				{
					routeData.DataTokens[keyValuePair2.Key] = keyValuePair2.Value;
				}
			}
			return routeData;
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00037948 File Offset: 0x00035B48
		public override VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values)
		{
			BoundUrl boundUrl = this._parsedRoute.Bind(requestContext.RouteData.Values, values, this.Defaults, this.Constraints);
			if (boundUrl == null)
			{
				return null;
			}
			if (!this.ProcessConstraints(requestContext.HttpContext, boundUrl.Values, RouteDirection.UrlGeneration))
			{
				return null;
			}
			VirtualPathData virtualPathData = new VirtualPathData(this, boundUrl.Url);
			if (this.DataTokens != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this.DataTokens)
				{
					virtualPathData.DataTokens[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			return virtualPathData;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00037A04 File Offset: 0x00035C04
		protected virtual bool ProcessConstraint(HttpContextBase httpContext, object constraint, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
		{
			IRouteConstraint routeConstraint = constraint as IRouteConstraint;
			if (routeConstraint != null)
			{
				return routeConstraint.Match(httpContext, this, parameterName, values, routeDirection);
			}
			string text = constraint as string;
			if (text == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("Route_ValidationMustBeStringOrCustomConstraint"), new object[]
				{
					parameterName,
					this.Url
				}));
			}
			object value;
			values.TryGetValue(parameterName, out value);
			string input = Convert.ToString(value, CultureInfo.InvariantCulture);
			string pattern = "^(" + text + ")$";
			return Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00037A98 File Offset: 0x00035C98
		private bool ProcessConstraints(HttpContextBase httpContext, RouteValueDictionary values, RouteDirection routeDirection)
		{
			if (this.Constraints != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this.Constraints)
				{
					if (!this.ProcessConstraint(httpContext, keyValuePair.Value, keyValuePair.Key, values, routeDirection))
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x040014C9 RID: 5321
		private const string HttpMethodParameterName = "httpMethod";

		// Token: 0x040014CA RID: 5322
		private string _url;

		// Token: 0x040014CB RID: 5323
		private ParsedRoute _parsedRoute;
	}
}
