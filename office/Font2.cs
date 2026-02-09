using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000141 RID: 321
	[Guid("000C039A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Font2 : _IMsoDispObj
	{
		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000AD9 RID: 2777
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000ADA RID: 2778
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000ADB RID: 2779
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000ADC RID: 2780
		// (set) Token: 0x06000ADD RID: 2781
		[DispId(2)]
		MsoTriState Bold { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000ADE RID: 2782
		// (set) Token: 0x06000ADF RID: 2783
		[DispId(3)]
		MsoTriState Italic { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000AE0 RID: 2784
		// (set) Token: 0x06000AE1 RID: 2785
		[DispId(4)]
		MsoTextStrike Strike { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000AE2 RID: 2786
		// (set) Token: 0x06000AE3 RID: 2787
		[DispId(5)]
		MsoTextCaps Caps { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000AE4 RID: 2788
		// (set) Token: 0x06000AE5 RID: 2789
		[DispId(6)]
		MsoTriState AutorotateNumbers { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000AE6 RID: 2790
		// (set) Token: 0x06000AE7 RID: 2791
		[DispId(7)]
		float BaselineOffset { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000AE8 RID: 2792
		// (set) Token: 0x06000AE9 RID: 2793
		[DispId(8)]
		float Kerning { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000AEA RID: 2794
		// (set) Token: 0x06000AEB RID: 2795
		[DispId(9)]
		float Size { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000AEC RID: 2796
		// (set) Token: 0x06000AED RID: 2797
		[DispId(10)]
		float Spacing { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000AEE RID: 2798
		// (set) Token: 0x06000AEF RID: 2799
		[DispId(11)]
		MsoTextUnderlineType UnderlineStyle { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000AF0 RID: 2800
		// (set) Token: 0x06000AF1 RID: 2801
		[DispId(12)]
		MsoTriState Allcaps { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06000AF2 RID: 2802
		// (set) Token: 0x06000AF3 RID: 2803
		[DispId(13)]
		MsoTriState DoubleStrikeThrough { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06000AF4 RID: 2804
		// (set) Token: 0x06000AF5 RID: 2805
		[DispId(14)]
		MsoTriState Equalize { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06000AF6 RID: 2806
		[DispId(15)]
		FillFormat Fill { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000AF7 RID: 2807
		[DispId(16)]
		GlowFormat Glow { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000AF8 RID: 2808
		[DispId(17)]
		ReflectionFormat Reflection { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000AF9 RID: 2809
		[DispId(18)]
		LineFormat Line { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000AFA RID: 2810
		[DispId(19)]
		ShadowFormat Shadow { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000AFB RID: 2811
		[DispId(20)]
		ColorFormat Highlight { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000AFC RID: 2812
		[DispId(21)]
		ColorFormat UnderlineColor { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000AFD RID: 2813
		// (set) Token: 0x06000AFE RID: 2814
		[DispId(22)]
		MsoTriState Smallcaps { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000AFF RID: 2815
		// (set) Token: 0x06000B00 RID: 2816
		[DispId(23)]
		MsoSoftEdgeType SoftEdgeFormat { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000B01 RID: 2817
		// (set) Token: 0x06000B02 RID: 2818
		[DispId(24)]
		MsoTriState StrikeThrough { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000B03 RID: 2819
		// (set) Token: 0x06000B04 RID: 2820
		[DispId(25)]
		MsoTriState Subscript { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000B05 RID: 2821
		// (set) Token: 0x06000B06 RID: 2822
		[DispId(26)]
		MsoTriState Superscript { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000B07 RID: 2823
		// (set) Token: 0x06000B08 RID: 2824
		[DispId(27)]
		MsoPresetTextEffect WordArtformat { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000B09 RID: 2825
		[DispId(28)]
		MsoTriState Embeddable { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000B0A RID: 2826
		[DispId(29)]
		MsoTriState Embedded { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000B0B RID: 2827
		// (set) Token: 0x06000B0C RID: 2828
		[DispId(30)]
		string Name { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000B0D RID: 2829
		// (set) Token: 0x06000B0E RID: 2830
		[DispId(31)]
		string NameAscii { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000B0F RID: 2831
		// (set) Token: 0x06000B10 RID: 2832
		[DispId(32)]
		string NameComplexScript { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000B11 RID: 2833
		// (set) Token: 0x06000B12 RID: 2834
		[DispId(33)]
		string NameFarEast { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000B13 RID: 2835
		// (set) Token: 0x06000B14 RID: 2836
		[DispId(34)]
		string NameOther { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
