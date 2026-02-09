using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000262 RID: 610
	[InterfaceType(2)]
	[Guid("000208C9-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface TickLabels
	{
		// Token: 0x170019ED RID: 6637
		// (get) Token: 0x06003467 RID: 13415
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170019EE RID: 6638
		// (get) Token: 0x06003468 RID: 13416
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170019EF RID: 6639
		// (get) Token: 0x06003469 RID: 13417
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600346A RID: 13418
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170019F0 RID: 6640
		// (get) Token: 0x0600346B RID: 13419
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170019F1 RID: 6641
		// (get) Token: 0x0600346C RID: 13420
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170019F2 RID: 6642
		// (get) Token: 0x0600346D RID: 13421
		// (set) Token: 0x0600346E RID: 13422
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170019F3 RID: 6643
		// (get) Token: 0x0600346F RID: 13423
		// (set) Token: 0x06003470 RID: 13424
		[DispId(194)]
		bool NumberFormatLinked { [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019F4 RID: 6644
		// (get) Token: 0x06003471 RID: 13425
		// (set) Token: 0x06003472 RID: 13426
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170019F5 RID: 6645
		// (get) Token: 0x06003473 RID: 13427
		// (set) Token: 0x06003474 RID: 13428
		[DispId(134)]
		XlTickLabelOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003475 RID: 13429
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170019F6 RID: 6646
		// (get) Token: 0x06003476 RID: 13430
		// (set) Token: 0x06003477 RID: 13431
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019F7 RID: 6647
		// (get) Token: 0x06003478 RID: 13432
		// (set) Token: 0x06003479 RID: 13433
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170019F8 RID: 6648
		// (get) Token: 0x0600347A RID: 13434
		[DispId(1890)]
		int Depth { [DispId(1890)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x0600347B RID: 13435
		// (set) Token: 0x0600347C RID: 13436
		[DispId(254)]
		int Offset { [DispId(254)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(254)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019FA RID: 6650
		// (get) Token: 0x0600347D RID: 13437
		// (set) Token: 0x0600347E RID: 13438
		[DispId(453)]
		int Alignment { [DispId(453)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(453)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
