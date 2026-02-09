using System;

namespace System.Web.Compilation
{
	// Token: 0x02000827 RID: 2087
	[Flags]
	public enum PrecompilationFlags
	{
		// Token: 0x04003396 RID: 13206
		Default = 0,
		// Token: 0x04003397 RID: 13207
		Updatable = 1,
		// Token: 0x04003398 RID: 13208
		OverwriteTarget = 2,
		// Token: 0x04003399 RID: 13209
		ForceDebug = 4,
		// Token: 0x0400339A RID: 13210
		Clean = 8,
		// Token: 0x0400339B RID: 13211
		CodeAnalysis = 16,
		// Token: 0x0400339C RID: 13212
		AllowPartiallyTrustedCallers = 32,
		// Token: 0x0400339D RID: 13213
		DelaySign = 64,
		// Token: 0x0400339E RID: 13214
		FixedNames = 128,
		// Token: 0x0400339F RID: 13215
		IgnoreBadImageFormatException = 256
	}
}
