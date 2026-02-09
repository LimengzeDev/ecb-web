using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000283 RID: 643
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("0002445A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AutoRecover
	{
		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x060036F3 RID: 14067
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x060036F4 RID: 14068
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x060036F5 RID: 14069
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x060036F6 RID: 14070
		// (set) Token: 0x060036F7 RID: 14071
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B7D RID: 7037
		// (get) Token: 0x060036F8 RID: 14072
		// (set) Token: 0x060036F9 RID: 14073
		[DispId(394)]
		int Time { [DispId(394)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(394)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B7E RID: 7038
		// (get) Token: 0x060036FA RID: 14074
		// (set) Token: 0x060036FB RID: 14075
		[DispId(291)]
		string Path { [DispId(291)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(291)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
