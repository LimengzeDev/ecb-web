using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003E5 RID: 997
	[__DynamicallyInvokable]
	public struct STGMEDIUM
	{
		// Token: 0x04002080 RID: 8320
		[__DynamicallyInvokable]
		public TYMED tymed;

		// Token: 0x04002081 RID: 8321
		public IntPtr unionmember;

		// Token: 0x04002082 RID: 8322
		[__DynamicallyInvokable]
		[MarshalAs(UnmanagedType.IUnknown)]
		public object pUnkForRelease;
	}
}
