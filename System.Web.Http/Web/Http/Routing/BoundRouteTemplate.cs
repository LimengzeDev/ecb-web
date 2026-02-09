using System;

namespace System.Web.Http.Routing
{
	// Token: 0x0200006E RID: 110
	internal class BoundRouteTemplate
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00009DD5 File Offset: 0x00007FD5
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00009DDD File Offset: 0x00007FDD
		public string BoundTemplate { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00009DE6 File Offset: 0x00007FE6
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00009DEE File Offset: 0x00007FEE
		public HttpRouteValueDictionary Values { get; set; }
	}
}
