using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000244 RID: 580
	[Guid("00020870-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface Interior
	{
		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x060031B9 RID: 12729
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x060031BA RID: 12730
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x060031BB RID: 12731
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x060031BC RID: 12732
		// (set) Token: 0x060031BD RID: 12733
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x060031BE RID: 12734
		// (set) Token: 0x060031BF RID: 12735
		[DispId(97)]
		object ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001862 RID: 6242
		// (get) Token: 0x060031C0 RID: 12736
		// (set) Token: 0x060031C1 RID: 12737
		[DispId(132)]
		object InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x060031C2 RID: 12738
		// (set) Token: 0x060031C3 RID: 12739
		[DispId(95)]
		object Pattern { [DispId(95)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(95)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x060031C4 RID: 12740
		// (set) Token: 0x060031C5 RID: 12741
		[DispId(100)]
		object PatternColor { [DispId(100)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x060031C6 RID: 12742
		// (set) Token: 0x060031C7 RID: 12743
		[DispId(98)]
		object PatternColorIndex { [DispId(98)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(98)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
