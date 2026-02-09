using System;
using System.Collections.Generic;

namespace System.Web.Caching
{
	// Token: 0x02000883 RID: 2179
	public interface IOutputCacheEntry
	{
		// Token: 0x17001CB4 RID: 7348
		// (get) Token: 0x0600669E RID: 26270
		// (set) Token: 0x0600669F RID: 26271
		List<HeaderElement> HeaderElements { get; set; }

		// Token: 0x17001CB5 RID: 7349
		// (get) Token: 0x060066A0 RID: 26272
		// (set) Token: 0x060066A1 RID: 26273
		List<ResponseElement> ResponseElements { get; set; }
	}
}
