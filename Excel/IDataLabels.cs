using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000169 RID: 361
	[TypeLibType(4112)]
	[Guid("000208B3-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDataLabels : IEnumerable
	{
		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x0600196C RID: 6508
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x0600196D RID: 6509
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x0600196E RID: 6510
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x0600196F RID: 6511
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001970 RID: 6512
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06001971 RID: 6513
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001972 RID: 6514
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06001973 RID: 6515
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06001974 RID: 6516
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001975 RID: 6517
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy9();

		// Token: 0x06001976 RID: 6518
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy10();

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06001977 RID: 6519
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06001978 RID: 6520
		// (set) Token: 0x06001979 RID: 6521
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600197A RID: 6522
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy13();

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x0600197B RID: 6523
		// (set) Token: 0x0600197C RID: 6524
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x0600197D RID: 6525
		// (set) Token: 0x0600197E RID: 6526
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600197F RID: 6527
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy16();

		// Token: 0x06001980 RID: 6528
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy17();

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06001981 RID: 6529
		// (set) Token: 0x06001982 RID: 6530
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06001983 RID: 6531
		// (set) Token: 0x06001984 RID: 6532
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06001985 RID: 6533
		// (set) Token: 0x06001986 RID: 6534
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06001987 RID: 6535
		// (set) Token: 0x06001988 RID: 6536
		[DispId(135)]
		bool AutoText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06001989 RID: 6537
		// (set) Token: 0x0600198A RID: 6538
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x0600198B RID: 6539
		// (set) Token: 0x0600198C RID: 6540
		[DispId(194)]
		bool NumberFormatLinked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x0600198D RID: 6541
		// (set) Token: 0x0600198E RID: 6542
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x0600198F RID: 6543
		// (set) Token: 0x06001990 RID: 6544
		[DispId(171)]
		bool ShowLegendKey { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06001991 RID: 6545
		// (set) Token: 0x06001992 RID: 6546
		[DispId(108)]
		object Type { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06001993 RID: 6547
		// (set) Token: 0x06001994 RID: 6548
		[DispId(133)]
		XlDataLabelPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06001995 RID: 6549
		// (set) Token: 0x06001996 RID: 6550
		[DispId(2022)]
		bool ShowSeriesName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06001997 RID: 6551
		// (set) Token: 0x06001998 RID: 6552
		[DispId(2023)]
		bool ShowCategoryName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06001999 RID: 6553
		// (set) Token: 0x0600199A RID: 6554
		[DispId(2024)]
		bool ShowValue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x0600199B RID: 6555
		// (set) Token: 0x0600199C RID: 6556
		[DispId(2025)]
		bool ShowPercentage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x0600199D RID: 6557
		// (set) Token: 0x0600199E RID: 6558
		[DispId(2026)]
		bool ShowBubbleSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x0600199F RID: 6559
		// (set) Token: 0x060019A0 RID: 6560
		[DispId(2027)]
		object Separator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060019A1 RID: 6561
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019A2 RID: 6562
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DataLabel Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060019A3 RID: 6563
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
