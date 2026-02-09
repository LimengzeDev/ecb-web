using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000235 RID: 565
	[Guid("0002441B-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[ComImport]
	public interface RefreshEvents
	{
		// Token: 0x060030A4 RID: 12452
		[DispId(1596)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeRefresh([In] [Out] ref bool Cancel);

		// Token: 0x060030A5 RID: 12453
		[DispId(1597)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AfterRefresh([In] bool Success);
	}
}
