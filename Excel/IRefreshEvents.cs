using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200014C RID: 332
	[Guid("0002441B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IRefreshEvents
	{
		// Token: 0x06001691 RID: 5777
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeRefresh([In] [Out] ref bool Cancel);

		// Token: 0x06001692 RID: 5778
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AfterRefresh([In] bool Success);
	}
}
