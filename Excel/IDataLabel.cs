using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000168 RID: 360
	[Guid("000208B2-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDataLabel
	{
		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06001933 RID: 6451
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06001934 RID: 6452
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06001935 RID: 6453
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06001936 RID: 6454
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001937 RID: 6455
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06001938 RID: 6456
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001939 RID: 6457
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x0600193A RID: 6458
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600193B RID: 6459
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x0600193C RID: 6460
		// (set) Token: 0x0600193D RID: 6461
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x0600193E RID: 6462
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x0600193F RID: 6463
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06001940 RID: 6464
		// (set) Token: 0x06001941 RID: 6465
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06001942 RID: 6466
		// (set) Token: 0x06001943 RID: 6467
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06001944 RID: 6468
		// (set) Token: 0x06001945 RID: 6469
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06001946 RID: 6470
		// (set) Token: 0x06001947 RID: 6471
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06001948 RID: 6472
		// (set) Token: 0x06001949 RID: 6473
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x0600194A RID: 6474
		// (set) Token: 0x0600194B RID: 6475
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x0600194C RID: 6476
		// (set) Token: 0x0600194D RID: 6477
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x0600194E RID: 6478
		// (set) Token: 0x0600194F RID: 6479
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06001950 RID: 6480
		// (set) Token: 0x06001951 RID: 6481
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06001952 RID: 6482
		// (set) Token: 0x06001953 RID: 6483
		[DispId(135)]
		bool AutoText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06001954 RID: 6484
		// (set) Token: 0x06001955 RID: 6485
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06001956 RID: 6486
		// (set) Token: 0x06001957 RID: 6487
		[DispId(194)]
		bool NumberFormatLinked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06001958 RID: 6488
		// (set) Token: 0x06001959 RID: 6489
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x0600195A RID: 6490
		// (set) Token: 0x0600195B RID: 6491
		[DispId(171)]
		bool ShowLegendKey { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x0600195C RID: 6492
		// (set) Token: 0x0600195D RID: 6493
		[DispId(108)]
		object Type { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x0600195E RID: 6494
		// (set) Token: 0x0600195F RID: 6495
		[DispId(133)]
		XlDataLabelPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06001960 RID: 6496
		// (set) Token: 0x06001961 RID: 6497
		[DispId(2022)]
		bool ShowSeriesName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06001962 RID: 6498
		// (set) Token: 0x06001963 RID: 6499
		[DispId(2023)]
		bool ShowCategoryName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06001964 RID: 6500
		// (set) Token: 0x06001965 RID: 6501
		[DispId(2024)]
		bool ShowValue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06001966 RID: 6502
		// (set) Token: 0x06001967 RID: 6503
		[DispId(2025)]
		bool ShowPercentage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06001968 RID: 6504
		// (set) Token: 0x06001969 RID: 6505
		[DispId(2026)]
		bool ShowBubbleSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x0600196A RID: 6506
		// (set) Token: 0x0600196B RID: 6507
		[DispId(2027)]
		object Separator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
