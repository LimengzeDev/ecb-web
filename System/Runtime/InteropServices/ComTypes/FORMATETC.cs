using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003DF RID: 991
	[__DynamicallyInvokable]
	public struct FORMATETC
	{
		// Token: 0x04002077 RID: 8311
		[__DynamicallyInvokable]
		[MarshalAs(UnmanagedType.U2)]
		public short cfFormat;

		// Token: 0x04002078 RID: 8312
		public IntPtr ptd;

		// Token: 0x04002079 RID: 8313
		[__DynamicallyInvokable]
		[MarshalAs(UnmanagedType.U4)]
		public DVASPECT dwAspect;

		// Token: 0x0400207A RID: 8314
		[__DynamicallyInvokable]
		public int lindex;

		// Token: 0x0400207B RID: 8315
		[__DynamicallyInvokable]
		[MarshalAs(UnmanagedType.U4)]
		public TYMED tymed;
	}
}
