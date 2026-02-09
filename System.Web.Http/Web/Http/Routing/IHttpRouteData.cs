using System;
using System.Collections.Generic;

namespace System.Web.Http.Routing
{
	// Token: 0x02000070 RID: 112
	public interface IHttpRouteData
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600025C RID: 604
		IHttpRoute Route { get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600025D RID: 605
		IDictionary<string, object> Values { get; }
	}
}
