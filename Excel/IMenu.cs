using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000F8 RID: 248
	[Guid("00020866-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMenu
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000833 RID: 2099
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000834 RID: 2100
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000835 RID: 2101
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000836 RID: 2102
		// (set) Token: 0x06000837 RID: 2103
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000838 RID: 2104
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000839 RID: 2105
		// (set) Token: 0x0600083A RID: 2106
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600083B RID: 2107
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x0600083C RID: 2108
		[DispId(593)]
		MenuItems MenuItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
