using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000265 RID: 613
	[InterfaceType(2)]
	[Guid("000208CD-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Legend
	{
		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x060034AD RID: 13485
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x060034AE RID: 13486
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x060034AF RID: 13487
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x060034B0 RID: 13488
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060034B1 RID: 13489
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x060034B2 RID: 13490
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060034B3 RID: 13491
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x060034B4 RID: 13492
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060034B5 RID: 13493
		[DispId(173)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LegendEntries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x060034B6 RID: 13494
		// (set) Token: 0x060034B7 RID: 13495
		[DispId(133)]
		XlLegendPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x060034B8 RID: 13496
		// (set) Token: 0x060034B9 RID: 13497
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060034BA RID: 13498
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x060034BB RID: 13499
		// (set) Token: 0x060034BC RID: 13500
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x060034BD RID: 13501
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x060034BE RID: 13502
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x060034BF RID: 13503
		// (set) Token: 0x060034C0 RID: 13504
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x060034C1 RID: 13505
		// (set) Token: 0x060034C2 RID: 13506
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x060034C3 RID: 13507
		// (set) Token: 0x060034C4 RID: 13508
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x060034C5 RID: 13509
		// (set) Token: 0x060034C6 RID: 13510
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
