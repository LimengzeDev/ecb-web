using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000280 RID: 640
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024457-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Watch
	{
		// Token: 0x17001B5A RID: 7002
		// (get) Token: 0x060036C8 RID: 14024
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B5B RID: 7003
		// (get) Token: 0x060036C9 RID: 14025
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B5C RID: 7004
		// (get) Token: 0x060036CA RID: 14026
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060036CB RID: 14027
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001B5D RID: 7005
		// (get) Token: 0x060036CC RID: 14028
		[DispId(222)]
		object Source { [DispId(222)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
