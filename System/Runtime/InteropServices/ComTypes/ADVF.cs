using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003DC RID: 988
	[Flags]
	[__DynamicallyInvokable]
	public enum ADVF
	{
		// Token: 0x04002068 RID: 8296
		[__DynamicallyInvokable]
		ADVF_NODATA = 1,
		// Token: 0x04002069 RID: 8297
		[__DynamicallyInvokable]
		ADVF_PRIMEFIRST = 2,
		// Token: 0x0400206A RID: 8298
		[__DynamicallyInvokable]
		ADVF_ONLYONCE = 4,
		// Token: 0x0400206B RID: 8299
		[__DynamicallyInvokable]
		ADVF_DATAONSTOP = 64,
		// Token: 0x0400206C RID: 8300
		[__DynamicallyInvokable]
		ADVFCACHE_NOHANDLER = 8,
		// Token: 0x0400206D RID: 8301
		[__DynamicallyInvokable]
		ADVFCACHE_FORCEBUILTIN = 16,
		// Token: 0x0400206E RID: 8302
		[__DynamicallyInvokable]
		ADVFCACHE_ONSAVE = 32
	}
}
