using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C2 RID: 194
	[SuppressUnmanagedCodeSecurity]
	[Guid("5EC35E09-B285-422c-83F5-1372384A42CC")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IEnlistmentShim
	{
		// Token: 0x06000533 RID: 1331
		void PrepareRequestDone(OletxPrepareVoteType voteType);

		// Token: 0x06000534 RID: 1332
		void CommitRequestDone();

		// Token: 0x06000535 RID: 1333
		void AbortRequestDone();
	}
}
