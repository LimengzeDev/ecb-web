using System;

namespace System.Web.Http.Routing
{
	// Token: 0x0200006F RID: 111
	public interface IHttpVirtualPathData
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000259 RID: 601
		IHttpRoute Route { get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600025A RID: 602
		// (set) Token: 0x0600025B RID: 603
		string VirtualPath { get; set; }
	}
}
