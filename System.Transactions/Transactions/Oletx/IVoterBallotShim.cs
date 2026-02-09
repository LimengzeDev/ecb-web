using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C0 RID: 192
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[SuppressUnmanagedCodeSecurity]
	[Guid("A5FAB903-21CB-49eb-93AE-EF72CD45169E")]
	[ComImport]
	internal interface IVoterBallotShim
	{
		// Token: 0x06000530 RID: 1328
		void Vote([MarshalAs(UnmanagedType.Bool)] bool voteYes);
	}
}
