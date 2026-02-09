using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000296 RID: 662
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("0002446D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface UserAccess
	{
		// Token: 0x17001BF8 RID: 7160
		// (get) Token: 0x060037AC RID: 14252
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001BF9 RID: 7161
		// (get) Token: 0x060037AD RID: 14253
		// (set) Token: 0x060037AE RID: 14254
		[DispId(2020)]
		bool AllowEdit { [DispId(2020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060037AF RID: 14255
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();
	}
}
