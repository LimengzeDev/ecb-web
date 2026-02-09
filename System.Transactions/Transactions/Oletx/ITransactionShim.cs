using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C3 RID: 195
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("279031AF-B00E-42e6-A617-79747E22DD22")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	internal interface ITransactionShim
	{
		// Token: 0x06000536 RID: 1334
		void Commit();

		// Token: 0x06000537 RID: 1335
		void Abort();

		// Token: 0x06000538 RID: 1336
		void GetITransactionNative([MarshalAs(UnmanagedType.Interface)] out IDtcTransaction transactionNative);

		// Token: 0x06000539 RID: 1337
		void Export([MarshalAs(UnmanagedType.U4)] uint whereaboutsSize, [MarshalAs(UnmanagedType.LPArray)] byte[] whereabouts, [MarshalAs(UnmanagedType.I4)] out int cookieIndex, [MarshalAs(UnmanagedType.U4)] out uint cookieSize, out CoTaskMemHandle cookieBuffer);

		// Token: 0x0600053A RID: 1338
		void CreateVoter(IntPtr managedIdentifier, [MarshalAs(UnmanagedType.Interface)] out IVoterBallotShim voterBallotShim);

		// Token: 0x0600053B RID: 1339
		void GetPropagationToken([MarshalAs(UnmanagedType.U4)] out uint propagationTokeSize, out CoTaskMemHandle propgationToken);

		// Token: 0x0600053C RID: 1340
		void Phase0Enlist(IntPtr managedIdentifier, [MarshalAs(UnmanagedType.Interface)] out IPhase0EnlistmentShim phase0EnlistmentShim);

		// Token: 0x0600053D RID: 1341
		void GetTransactionDoNotUse(out IntPtr transaction);
	}
}
