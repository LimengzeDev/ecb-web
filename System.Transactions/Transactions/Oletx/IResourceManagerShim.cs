using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C4 RID: 196
	[Guid("27C73B91-99F5-46d5-A247-732A1A16529E")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	internal interface IResourceManagerShim
	{
		// Token: 0x0600053E RID: 1342
		void Enlist([MarshalAs(UnmanagedType.Interface)] ITransactionShim transactionShim, IntPtr managedIdentifier, [MarshalAs(UnmanagedType.Interface)] out IEnlistmentShim enlistmentShim);

		// Token: 0x0600053F RID: 1343
		void Reenlist([MarshalAs(UnmanagedType.U4)] uint prepareInfoSize, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] prepareInfo, out OletxTransactionOutcome outcome);

		// Token: 0x06000540 RID: 1344
		void ReenlistComplete();
	}
}
