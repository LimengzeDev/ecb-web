using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000234 RID: 564
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024427-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Comment
	{
		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x06003099 RID: 12441
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x0600309A RID: 12442
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x0600309B RID: 12443
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x0600309C RID: 12444
		[DispId(574)]
		string Author { [DispId(574)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x0600309D RID: 12445
		[DispId(1582)]
		Shape Shape { [DispId(1582)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x0600309E RID: 12446
		// (set) Token: 0x0600309F RID: 12447
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060030A0 RID: 12448
		[DispId(138)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Text([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x060030A1 RID: 12449
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060030A2 RID: 12450
		[DispId(502)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Next();

		// Token: 0x060030A3 RID: 12451
		[DispId(503)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Previous();
	}
}
