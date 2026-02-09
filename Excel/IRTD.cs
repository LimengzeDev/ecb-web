using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B4 RID: 436
	[TypeLibType(4112)]
	[Guid("0002446E-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IRTD
	{
		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06001E23 RID: 7715
		// (set) Token: 0x06001E24 RID: 7716
		[DispId(2240)]
		int ThrottleInterval { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E25 RID: 7717
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshData();

		// Token: 0x06001E26 RID: 7718
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RestartServers();
	}
}
