using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C1 RID: 193
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("55FF6514-948A-4307-A692-73B84E2AF53E")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	internal interface IPhase0EnlistmentShim
	{
		// Token: 0x06000531 RID: 1329
		void Unenlist();

		// Token: 0x06000532 RID: 1330
		void Phase0Done([MarshalAs(UnmanagedType.Bool)] bool voteYes);
	}
}
