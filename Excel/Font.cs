using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C5 RID: 453
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002084D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Font
	{
		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06001EE0 RID: 7904
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06001EE1 RID: 7905
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06001EE2 RID: 7906
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06001EE3 RID: 7907
		// (set) Token: 0x06001EE4 RID: 7908
		[DispId(180)]
		object Background { [DispId(180)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(180)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06001EE5 RID: 7909
		// (set) Token: 0x06001EE6 RID: 7910
		[DispId(96)]
		object Bold { [DispId(96)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(96)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06001EE7 RID: 7911
		// (set) Token: 0x06001EE8 RID: 7912
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06001EE9 RID: 7913
		// (set) Token: 0x06001EEA RID: 7914
		[DispId(97)]
		object ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06001EEB RID: 7915
		// (set) Token: 0x06001EEC RID: 7916
		[DispId(177)]
		object FontStyle { [DispId(177)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(177)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06001EED RID: 7917
		// (set) Token: 0x06001EEE RID: 7918
		[DispId(101)]
		object Italic { [DispId(101)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(101)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06001EEF RID: 7919
		// (set) Token: 0x06001EF0 RID: 7920
		[DispId(110)]
		object Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06001EF1 RID: 7921
		// (set) Token: 0x06001EF2 RID: 7922
		[DispId(221)]
		object OutlineFont { [DispId(221)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(221)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06001EF3 RID: 7923
		// (set) Token: 0x06001EF4 RID: 7924
		[DispId(103)]
		object Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06001EF5 RID: 7925
		// (set) Token: 0x06001EF6 RID: 7926
		[DispId(104)]
		object Size { [DispId(104)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(104)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06001EF7 RID: 7927
		// (set) Token: 0x06001EF8 RID: 7928
		[DispId(105)]
		object Strikethrough { [DispId(105)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(105)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06001EF9 RID: 7929
		// (set) Token: 0x06001EFA RID: 7930
		[DispId(179)]
		object Subscript { [DispId(179)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(179)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06001EFB RID: 7931
		// (set) Token: 0x06001EFC RID: 7932
		[DispId(178)]
		object Superscript { [DispId(178)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(178)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06001EFD RID: 7933
		// (set) Token: 0x06001EFE RID: 7934
		[DispId(106)]
		object Underline { [DispId(106)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(106)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
