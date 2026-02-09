using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001E1 RID: 481
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("00020866-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Menu
	{
		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06002246 RID: 8774
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06002247 RID: 8775
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06002248 RID: 8776
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06002249 RID: 8777
		// (set) Token: 0x0600224A RID: 8778
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600224B RID: 8779
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x0600224C RID: 8780
		// (set) Token: 0x0600224D RID: 8781
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x0600224E RID: 8782
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x0600224F RID: 8783
		[DispId(593)]
		MenuItems MenuItems { [DispId(593)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
