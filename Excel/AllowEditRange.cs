using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000294 RID: 660
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("0002446B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AllowEditRange
	{
		// Token: 0x17001BF2 RID: 7154
		// (get) Token: 0x0600379E RID: 14238
		// (set) Token: 0x0600379F RID: 14239
		[DispId(199)]
		string Title { [DispId(199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001BF3 RID: 7155
		// (get) Token: 0x060037A0 RID: 14240
		// (set) Token: 0x060037A1 RID: 14241
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x060037A2 RID: 14242
		[DispId(2237)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ChangePassword([MarshalAs(UnmanagedType.BStr)] [In] string Password);

		// Token: 0x060037A3 RID: 14243
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060037A4 RID: 14244
		[DispId(285)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17001BF4 RID: 7156
		// (get) Token: 0x060037A5 RID: 14245
		[DispId(2238)]
		UserAccessList Users { [DispId(2238)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
