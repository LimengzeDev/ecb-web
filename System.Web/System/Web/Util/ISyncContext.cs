using System;

namespace System.Web.Util
{
	// Token: 0x020001DF RID: 479
	internal interface ISyncContext
	{
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060017AD RID: 6061
		HttpContext HttpContext { get; }

		// Token: 0x060017AE RID: 6062
		ISyncContextLock Enter();
	}
}
