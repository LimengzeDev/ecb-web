using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001DF RID: 479
	[TypeLibType(4112)]
	[Guid("00020864-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface MenuBar
	{
		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06002233 RID: 8755
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06002234 RID: 8756
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06002235 RID: 8757
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002236 RID: 8758
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06002237 RID: 8759
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06002238 RID: 8760
		// (set) Token: 0x06002239 RID: 8761
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600223A RID: 8762
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x0600223B RID: 8763
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x0600223C RID: 8764
		[DispId(591)]
		Menus Menus { [DispId(591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600223D RID: 8765
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Reset();
	}
}
