using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C6 RID: 198
	[SuppressUnmanagedCodeSecurity]
	[Guid("0fb15084-af41-11ce-bd2b-204c4f4f5020")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ITransactionNativeInternal
	{
		// Token: 0x06000549 RID: 1353
		void Commit(int retaining, [MarshalAs(UnmanagedType.I4)] OletxXacttc commitType, int reserved);

		// Token: 0x0600054A RID: 1354
		void Abort(IntPtr reason, int retaining, int async);

		// Token: 0x0600054B RID: 1355
		void GetTransactionInfo(out OletxXactTransInfo xactInfo);
	}
}
