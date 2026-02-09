using System;

namespace System.Diagnostics
{
	// Token: 0x020004E8 RID: 1256
	[Flags]
	public enum PerformanceCounterPermissionAccess
	{
		// Token: 0x040027E5 RID: 10213
		[Obsolete("This member has been deprecated.  Use System.Diagnostics.PerformanceCounter.PerformanceCounterPermissionAccess.Read instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Browse = 1,
		// Token: 0x040027E6 RID: 10214
		[Obsolete("This member has been deprecated.  Use System.Diagnostics.PerformanceCounter.PerformanceCounterPermissionAccess.Write instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Instrument = 3,
		// Token: 0x040027E7 RID: 10215
		None = 0,
		// Token: 0x040027E8 RID: 10216
		Read = 1,
		// Token: 0x040027E9 RID: 10217
		Write = 2,
		// Token: 0x040027EA RID: 10218
		Administer = 7
	}
}
