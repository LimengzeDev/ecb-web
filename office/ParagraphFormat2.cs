using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000140 RID: 320
	[Guid("000C0399-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ParagraphFormat2 : _IMsoDispObj
	{
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000AB4 RID: 2740
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000AB5 RID: 2741
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000AB6 RID: 2742
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000AB7 RID: 2743
		// (set) Token: 0x06000AB8 RID: 2744
		[DispId(2)]
		MsoParagraphAlignment Alignment { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000AB9 RID: 2745
		// (set) Token: 0x06000ABA RID: 2746
		[DispId(3)]
		MsoBaselineAlignment BaselineAlignment { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000ABB RID: 2747
		[DispId(4)]
		BulletFormat2 Bullet { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000ABC RID: 2748
		// (set) Token: 0x06000ABD RID: 2749
		[DispId(5)]
		MsoTriState FarEastLineBreakLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000ABE RID: 2750
		// (set) Token: 0x06000ABF RID: 2751
		[DispId(6)]
		float FirstLineIndent { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000AC0 RID: 2752
		// (set) Token: 0x06000AC1 RID: 2753
		[DispId(7)]
		MsoTriState HangingPunctuation { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000AC2 RID: 2754
		// (set) Token: 0x06000AC3 RID: 2755
		[DispId(8)]
		int IndentLevel { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000AC4 RID: 2756
		// (set) Token: 0x06000AC5 RID: 2757
		[DispId(9)]
		float LeftIndent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000AC6 RID: 2758
		// (set) Token: 0x06000AC7 RID: 2759
		[DispId(10)]
		MsoTriState LineRuleAfter { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000AC8 RID: 2760
		// (set) Token: 0x06000AC9 RID: 2761
		[DispId(11)]
		MsoTriState LineRuleBefore { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000ACA RID: 2762
		// (set) Token: 0x06000ACB RID: 2763
		[DispId(12)]
		MsoTriState LineRuleWithin { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000ACC RID: 2764
		// (set) Token: 0x06000ACD RID: 2765
		[DispId(13)]
		float RightIndent { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000ACE RID: 2766
		// (set) Token: 0x06000ACF RID: 2767
		[DispId(14)]
		float SpaceAfter { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000AD0 RID: 2768
		// (set) Token: 0x06000AD1 RID: 2769
		[DispId(15)]
		float SpaceBefore { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000AD2 RID: 2770
		// (set) Token: 0x06000AD3 RID: 2771
		[DispId(16)]
		float SpaceWithin { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000AD4 RID: 2772
		[DispId(17)]
		TabStops2 TabStops { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000AD5 RID: 2773
		// (set) Token: 0x06000AD6 RID: 2774
		[DispId(18)]
		MsoTextDirection TextDirection { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000AD7 RID: 2775
		// (set) Token: 0x06000AD8 RID: 2776
		[DispId(19)]
		MsoTriState WordWrap { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
