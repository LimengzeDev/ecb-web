using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003E6 RID: 998
	[Flags]
	[__DynamicallyInvokable]
	public enum TYMED
	{
		// Token: 0x04002084 RID: 8324
		[__DynamicallyInvokable]
		TYMED_HGLOBAL = 1,
		// Token: 0x04002085 RID: 8325
		[__DynamicallyInvokable]
		TYMED_FILE = 2,
		// Token: 0x04002086 RID: 8326
		[__DynamicallyInvokable]
		TYMED_ISTREAM = 4,
		// Token: 0x04002087 RID: 8327
		[__DynamicallyInvokable]
		TYMED_ISTORAGE = 8,
		// Token: 0x04002088 RID: 8328
		[__DynamicallyInvokable]
		TYMED_GDI = 16,
		// Token: 0x04002089 RID: 8329
		[__DynamicallyInvokable]
		TYMED_MFPICT = 32,
		// Token: 0x0400208A RID: 8330
		[__DynamicallyInvokable]
		TYMED_ENHMF = 64,
		// Token: 0x0400208B RID: 8331
		[__DynamicallyInvokable]
		TYMED_NULL = 0
	}
}
