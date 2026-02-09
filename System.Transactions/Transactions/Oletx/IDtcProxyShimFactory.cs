using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C5 RID: 197
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[SuppressUnmanagedCodeSecurity]
	[Guid("467C8BCB-BDDE-4885-B143-317107468275")]
	[ComImport]
	internal interface IDtcProxyShimFactory
	{
		// Token: 0x06000541 RID: 1345
		void ConnectToProxy([MarshalAs(UnmanagedType.LPWStr)] string nodeName, Guid resourceManagerIdentifier, IntPtr managedIdentifier, [MarshalAs(UnmanagedType.Bool)] out bool nodeNameMatches, [MarshalAs(UnmanagedType.U4)] out uint whereaboutsSize, out CoTaskMemHandle whereaboutsBuffer, [MarshalAs(UnmanagedType.Interface)] out IResourceManagerShim resourceManagerShim);

		// Token: 0x06000542 RID: 1346
		void GetNotification(out IntPtr managedIdentifier, [MarshalAs(UnmanagedType.I4)] out ShimNotificationType shimNotificationType, [MarshalAs(UnmanagedType.Bool)] out bool isSinglePhase, [MarshalAs(UnmanagedType.Bool)] out bool abortingHint, [MarshalAs(UnmanagedType.Bool)] out bool releaseRequired, [MarshalAs(UnmanagedType.U4)] out uint prepareInfoSize, out CoTaskMemHandle prepareInfo);

		// Token: 0x06000543 RID: 1347
		void ReleaseNotificationLock();

		// Token: 0x06000544 RID: 1348
		void BeginTransaction([MarshalAs(UnmanagedType.U4)] uint timeout, OletxTransactionIsolationLevel isolationLevel, IntPtr managedIdentifier, out Guid transactionIdentifier, [MarshalAs(UnmanagedType.Interface)] out ITransactionShim transactionShim);

		// Token: 0x06000545 RID: 1349
		void CreateResourceManager(Guid resourceManagerIdentifier, IntPtr managedIdentifier, [MarshalAs(UnmanagedType.Interface)] out IResourceManagerShim resourceManagerShim);

		// Token: 0x06000546 RID: 1350
		void Import([MarshalAs(UnmanagedType.U4)] uint cookieSize, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] byte[] cookie, IntPtr managedIdentifier, out Guid transactionIdentifier, out OletxTransactionIsolationLevel isolationLevel, [MarshalAs(UnmanagedType.Interface)] out ITransactionShim transactionShim);

		// Token: 0x06000547 RID: 1351
		void ReceiveTransaction([MarshalAs(UnmanagedType.U4)] uint propgationTokenSize, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] byte[] propgationToken, IntPtr managedIdentifier, out Guid transactionIdentifier, out OletxTransactionIsolationLevel isolationLevel, [MarshalAs(UnmanagedType.Interface)] out ITransactionShim transactionShim);

		// Token: 0x06000548 RID: 1352
		void CreateTransactionShim([MarshalAs(UnmanagedType.Interface)] IDtcTransaction transactionNative, IntPtr managedIdentifier, out Guid transactionIdentifier, out OletxTransactionIsolationLevel isolationLevel, [MarshalAs(UnmanagedType.Interface)] out ITransactionShim transactionShim);
	}
}
