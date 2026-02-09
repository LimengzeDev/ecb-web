using System;

namespace System.Diagnostics
{
	// Token: 0x020004CD RID: 1229
	public enum EventLogEntryType
	{
		// Token: 0x0400274E RID: 10062
		Error = 1,
		// Token: 0x0400274F RID: 10063
		Warning,
		// Token: 0x04002750 RID: 10064
		Information = 4,
		// Token: 0x04002751 RID: 10065
		SuccessAudit = 8,
		// Token: 0x04002752 RID: 10066
		FailureAudit = 16
	}
}
