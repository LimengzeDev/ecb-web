using System;

namespace System.Diagnostics
{
	// Token: 0x020004CF RID: 1231
	[Flags]
	public enum EventLogPermissionAccess
	{
		// Token: 0x04002755 RID: 10069
		None = 0,
		// Token: 0x04002756 RID: 10070
		Write = 16,
		// Token: 0x04002757 RID: 10071
		Administer = 48,
		// Token: 0x04002758 RID: 10072
		[Obsolete("This member has been deprecated.  Please use System.Diagnostics.EventLogPermissionAccess.Administer instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Browse = 2,
		// Token: 0x04002759 RID: 10073
		[Obsolete("This member has been deprecated.  Please use System.Diagnostics.EventLogPermissionAccess.Write instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Instrument = 6,
		// Token: 0x0400275A RID: 10074
		[Obsolete("This member has been deprecated.  Please use System.Diagnostics.EventLogPermissionAccess.Administer instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Audit = 10
	}
}
