using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000297 RID: 663
	[InterfaceType(2)]
	[Guid("0002446E-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface RTD
	{
		// Token: 0x17001BFA RID: 7162
		// (get) Token: 0x060037B0 RID: 14256
		// (set) Token: 0x060037B1 RID: 14257
		[DispId(2240)]
		int ThrottleInterval { [DispId(2240)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2240)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060037B2 RID: 14258
		[DispId(2241)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RefreshData();

		// Token: 0x060037B3 RID: 14259
		[DispId(2242)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RestartServers();
	}
}
