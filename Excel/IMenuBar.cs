using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000F6 RID: 246
	[TypeLibType(4112)]
	[Guid("00020864-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IMenuBar
	{
		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000820 RID: 2080
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000821 RID: 2081
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000822 RID: 2082
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000823 RID: 2083
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000824 RID: 2084
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000825 RID: 2085
		// (set) Token: 0x06000826 RID: 2086
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000827 RID: 2087
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000828 RID: 2088
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000829 RID: 2089
		[DispId(591)]
		Menus Menus { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600082A RID: 2090
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();
	}
}
