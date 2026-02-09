using System;
using System.Security;

namespace System.Net
{
	// Token: 0x020001F0 RID: 496
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeContextBuffer_SECURITY : SafeFreeContextBuffer
	{
		// Token: 0x060012F1 RID: 4849 RVA: 0x00063F84 File Offset: 0x00062184
		internal SafeFreeContextBuffer_SECURITY()
		{
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00063F8C File Offset: 0x0006218C
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles_SECURITY.FreeContextBuffer(this.handle) == 0;
		}
	}
}
