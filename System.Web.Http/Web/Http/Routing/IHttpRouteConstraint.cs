using System;
using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing
{
	// Token: 0x02000072 RID: 114
	public interface IHttpRouteConstraint
	{
		// Token: 0x06000265 RID: 613
		bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection);
	}
}
