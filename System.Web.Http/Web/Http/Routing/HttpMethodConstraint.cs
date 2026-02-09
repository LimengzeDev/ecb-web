using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;

namespace System.Web.Http.Routing
{
	// Token: 0x02000073 RID: 115
	public class HttpMethodConstraint : IHttpRouteConstraint
	{
		// Token: 0x06000266 RID: 614 RVA: 0x00009DFF File Offset: 0x00007FFF
		public HttpMethodConstraint(params HttpMethod[] allowedMethods)
		{
			if (allowedMethods == null)
			{
				throw Error.ArgumentNull("allowedMethods");
			}
			this.AllowedMethods = new Collection<HttpMethod>(allowedMethods);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00009E21 File Offset: 0x00008021
		// (set) Token: 0x06000268 RID: 616 RVA: 0x00009E29 File Offset: 0x00008029
		public Collection<HttpMethod> AllowedMethods { get; private set; }

		// Token: 0x06000269 RID: 617 RVA: 0x00009E34 File Offset: 0x00008034
		protected virtual bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			if (parameterName == null)
			{
				throw Error.ArgumentNull("parameterName");
			}
			if (values == null)
			{
				throw Error.ArgumentNull("values");
			}
			switch (routeDirection)
			{
			case HttpRouteDirection.UriResolution:
				return this.AllowedMethods.Contains(request.Method);
			case HttpRouteDirection.UriGeneration:
			{
				HttpMethod item;
				return !values.TryGetValue(parameterName, out item) || this.AllowedMethods.Contains(item);
			}
			default:
				throw Error.InvalidEnumArgument(string.Empty, (int)routeDirection, typeof(HttpRouteDirection));
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009ED0 File Offset: 0x000080D0
		bool IHttpRouteConstraint.Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
		{
			return this.Match(request, route, parameterName, values, routeDirection);
		}
	}
}
