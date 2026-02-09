using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000243 RID: 579
	[Guid("00020854-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface Border
	{
		// Token: 0x17001856 RID: 6230
		// (get) Token: 0x060031AE RID: 12718
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001857 RID: 6231
		// (get) Token: 0x060031AF RID: 12719
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x060031B0 RID: 12720
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x060031B1 RID: 12721
		// (set) Token: 0x060031B2 RID: 12722
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x060031B3 RID: 12723
		// (set) Token: 0x060031B4 RID: 12724
		[DispId(97)]
		object ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x060031B5 RID: 12725
		// (set) Token: 0x060031B6 RID: 12726
		[DispId(119)]
		object LineStyle { [DispId(119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700185C RID: 6236
		// (get) Token: 0x060031B7 RID: 12727
		// (set) Token: 0x060031B8 RID: 12728
		[DispId(120)]
		object Weight { [DispId(120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
