using System;
using System.Runtime.InteropServices;

namespace System.Transactions
{
	// Token: 0x02000070 RID: 112
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0fb15084-af41-11ce-bd2b-204c4f4f5020")]
	[ComImport]
	public interface IDtcTransaction
	{
		// Token: 0x06000351 RID: 849
		void Commit(int retaining, [MarshalAs(UnmanagedType.I4)] int commitType, int reserved);

		// Token: 0x06000352 RID: 850
		void Abort(IntPtr reason, int retaining, int async);

		// Token: 0x06000353 RID: 851
		void GetTransactionInfo(IntPtr transactionInformation);
	}
}
