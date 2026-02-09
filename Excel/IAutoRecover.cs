using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A0 RID: 416
	[Guid("0002445A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAutoRecover
	{
		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06001D66 RID: 7526
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06001D67 RID: 7527
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06001D68 RID: 7528
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06001D69 RID: 7529
		// (set) Token: 0x06001D6A RID: 7530
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06001D6B RID: 7531
		// (set) Token: 0x06001D6C RID: 7532
		[DispId(394)]
		int Time { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06001D6D RID: 7533
		// (set) Token: 0x06001D6E RID: 7534
		[DispId(291)]
		string Path { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
