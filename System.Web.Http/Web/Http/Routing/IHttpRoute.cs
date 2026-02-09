using System;
using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing
{
	// Token: 0x02000071 RID: 113
	public interface IHttpRoute
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600025E RID: 606
		string RouteTemplate { get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600025F RID: 607
		IDictionary<string, object> Defaults { get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000260 RID: 608
		IDictionary<string, object> Constraints { get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000261 RID: 609
		IDictionary<string, object> DataTokens { get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000262 RID: 610
		HttpMessageHandler Handler { get; }

		// Token: 0x06000263 RID: 611
		IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request);

		// Token: 0x06000264 RID: 612
		IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values);
	}
}
