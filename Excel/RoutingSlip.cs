using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000222 RID: 546
	[InterfaceType(2)]
	[Guid("000208AA-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface RoutingSlip
	{
		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x06002E7D RID: 11901
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x06002E7E RID: 11902
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x06002E7F RID: 11903
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x06002E80 RID: 11904
		// (set) Token: 0x06002E81 RID: 11905
		[DispId(955)]
		XlRoutingSlipDelivery Delivery { [DispId(955)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(955)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x06002E82 RID: 11906
		// (set) Token: 0x06002E83 RID: 11907
		[DispId(954)]
		object Message { [DispId(954)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(954)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x06002E84 RID: 11908
		// (set) Token: 0x06002E85 RID: 11909
		[DispId(952)]
		object Recipients { [DispId(952)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(952)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x06002E86 RID: 11910
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reset();

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x06002E87 RID: 11911
		// (set) Token: 0x06002E88 RID: 11912
		[DispId(956)]
		bool ReturnWhenDone { [DispId(956)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(956)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x06002E89 RID: 11913
		[DispId(958)]
		XlRoutingSlipStatus Status { [DispId(958)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x06002E8A RID: 11914
		// (set) Token: 0x06002E8B RID: 11915
		[DispId(953)]
		object Subject { [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x06002E8C RID: 11916
		// (set) Token: 0x06002E8D RID: 11917
		[DispId(957)]
		bool TrackStatus { [DispId(957)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(957)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
