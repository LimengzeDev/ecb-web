using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x0200012D RID: 301
	internal struct IssuerListInfoEx
	{
		// Token: 0x06000B37 RID: 2871 RVA: 0x0003DA34 File Offset: 0x0003BC34
		public unsafe IssuerListInfoEx(SafeHandle handle, byte[] nativeBuffer)
		{
			this.aIssuers = handle;
			fixed (byte* ptr = nativeBuffer)
			{
				this.cIssuers = ((uint*)ptr)[IntPtr.Size / 4];
			}
		}

		// Token: 0x0400100C RID: 4108
		public SafeHandle aIssuers;

		// Token: 0x0400100D RID: 4109
		public uint cIssuers;
	}
}
