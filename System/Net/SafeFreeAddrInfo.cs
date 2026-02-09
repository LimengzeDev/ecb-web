using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001E7 RID: 487
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeAddrInfo : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012D6 RID: 4822 RVA: 0x00063C84 File Offset: 0x00061E84
		private SafeFreeAddrInfo() : base(true)
		{
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x00063C8D File Offset: 0x00061E8D
		internal static int GetAddrInfo(string nodename, string servicename, ref AddressInfo hints, out SafeFreeAddrInfo outAddrInfo)
		{
			return UnsafeNclNativeMethods.SafeNetHandlesXPOrLater.GetAddrInfoW(nodename, servicename, ref hints, out outAddrInfo);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00063C98 File Offset: 0x00061E98
		protected override bool ReleaseHandle()
		{
			UnsafeNclNativeMethods.SafeNetHandlesXPOrLater.freeaddrinfo(this.handle);
			return true;
		}

		// Token: 0x04001517 RID: 5399
		private const string WS2_32 = "ws2_32.dll";
	}
}
