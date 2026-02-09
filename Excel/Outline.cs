using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000223 RID: 547
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000208AB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Outline
	{
		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x06002E8E RID: 11918
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06002E8F RID: 11919
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06002E90 RID: 11920
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06002E91 RID: 11921
		// (set) Token: 0x06002E92 RID: 11922
		[DispId(959)]
		bool AutomaticStyles { [DispId(959)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(959)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002E93 RID: 11923
		[DispId(960)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowLevels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowLevels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnLevels);

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x06002E94 RID: 11924
		// (set) Token: 0x06002E95 RID: 11925
		[DispId(961)]
		XlSummaryColumn SummaryColumn { [DispId(961)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(961)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06002E96 RID: 11926
		// (set) Token: 0x06002E97 RID: 11927
		[DispId(902)]
		XlSummaryRow SummaryRow { [DispId(902)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(902)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
