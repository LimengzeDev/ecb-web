using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000238 RID: 568
	[InterfaceType(2)]
	[Guid("0002442A-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Parameter
	{
		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x06003127 RID: 12583
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x06003128 RID: 12584
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x06003129 RID: 12585
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170017FF RID: 6143
		// (get) Token: 0x0600312A RID: 12586
		// (set) Token: 0x0600312B RID: 12587
		[DispId(722)]
		XlParameterDataType DataType { [DispId(722)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(722)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001800 RID: 6144
		// (get) Token: 0x0600312C RID: 12588
		[DispId(108)]
		XlParameterType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001801 RID: 6145
		// (get) Token: 0x0600312D RID: 12589
		[DispId(1599)]
		string PromptString { [DispId(1599)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x0600312E RID: 12590
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x0600312F RID: 12591
		[DispId(1600)]
		Range SourceRange { [DispId(1600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06003130 RID: 12592
		// (set) Token: 0x06003131 RID: 12593
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003132 RID: 12594
		[DispId(1601)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetParam([In] XlParameterType Type, [MarshalAs(UnmanagedType.Struct)] [In] object Value);

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x06003133 RID: 12595
		// (set) Token: 0x06003134 RID: 12596
		[DispId(1879)]
		bool RefreshOnChange { [DispId(1879)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1879)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
