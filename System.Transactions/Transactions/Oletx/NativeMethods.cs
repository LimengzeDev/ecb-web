using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000B7 RID: 183
	[SuppressUnmanagedCodeSecurity]
	internal static class NativeMethods
	{
		// Token: 0x0600052D RID: 1325
		[DllImport("System.Transactions.Dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal static extern int GetNotificationFactory(SafeHandle notificationEventHandle, [MarshalAs(UnmanagedType.Interface)] out IDtcProxyShimFactory ppProxyShimFactory);

		// Token: 0x0400024E RID: 590
		internal static int S_OK = 0;

		// Token: 0x0400024F RID: 591
		internal static int E_FAIL = -2147467259;

		// Token: 0x04000250 RID: 592
		internal static int XACT_S_READONLY = 315394;

		// Token: 0x04000251 RID: 593
		internal static int XACT_S_SINGLEPHASE = 315401;

		// Token: 0x04000252 RID: 594
		internal static int XACT_E_ABORTED = -2147168231;

		// Token: 0x04000253 RID: 595
		internal static int XACT_E_NOTRANSACTION = -2147168242;

		// Token: 0x04000254 RID: 596
		internal static int XACT_E_CONNECTION_DOWN = -2147168228;

		// Token: 0x04000255 RID: 597
		internal static int XACT_E_REENLISTTIMEOUT = -2147168226;

		// Token: 0x04000256 RID: 598
		internal static int XACT_E_RECOVERYALREADYDONE = -2147167996;

		// Token: 0x04000257 RID: 599
		internal static int XACT_E_TMNOTAVAILABLE = -2147168229;

		// Token: 0x04000258 RID: 600
		internal static int XACT_E_INDOUBT = -2147168234;

		// Token: 0x04000259 RID: 601
		internal static int XACT_E_ALREADYINPROGRESS = -2147168232;

		// Token: 0x0400025A RID: 602
		internal static int XACT_E_TOOMANY_ENLISTMENTS = -2147167999;

		// Token: 0x0400025B RID: 603
		internal static int XACT_E_PROTOCOL = -2147167995;

		// Token: 0x0400025C RID: 604
		internal static int XACT_E_FIRST = -2147168256;

		// Token: 0x0400025D RID: 605
		internal static int XACT_E_LAST = -2147168215;

		// Token: 0x0400025E RID: 606
		internal static int XACT_E_NOTSUPPORTED = -2147168241;

		// Token: 0x0400025F RID: 607
		internal static int XACT_E_NETWORK_TX_DISABLED = -2147168220;
	}
}
