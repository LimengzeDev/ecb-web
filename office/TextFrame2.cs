using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000144 RID: 324
	[Guid("000C0398-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextFrame2 : _IMsoDispObj
	{
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06000B49 RID: 2889
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06000B4A RID: 2890
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06000B4B RID: 2891
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06000B4C RID: 2892
		// (set) Token: 0x06000B4D RID: 2893
		[DispId(100)]
		float MarginBottom { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06000B4E RID: 2894
		// (set) Token: 0x06000B4F RID: 2895
		[DispId(101)]
		float MarginLeft { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06000B50 RID: 2896
		// (set) Token: 0x06000B51 RID: 2897
		[DispId(102)]
		float MarginRight { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06000B52 RID: 2898
		// (set) Token: 0x06000B53 RID: 2899
		[DispId(103)]
		float MarginTop { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06000B54 RID: 2900
		// (set) Token: 0x06000B55 RID: 2901
		[DispId(104)]
		MsoTextOrientation Orientation { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06000B56 RID: 2902
		// (set) Token: 0x06000B57 RID: 2903
		[DispId(105)]
		MsoHorizontalAnchor HorizontalAnchor { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06000B58 RID: 2904
		// (set) Token: 0x06000B59 RID: 2905
		[DispId(106)]
		MsoVerticalAnchor VerticalAnchor { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06000B5A RID: 2906
		// (set) Token: 0x06000B5B RID: 2907
		[DispId(107)]
		MsoPathFormat PathFormat { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06000B5C RID: 2908
		// (set) Token: 0x06000B5D RID: 2909
		[DispId(108)]
		MsoWarpFormat WarpFormat { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06000B5E RID: 2910
		// (set) Token: 0x06000B5F RID: 2911
		[DispId(109)]
		MsoPresetTextEffect WordArtformat { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06000B60 RID: 2912
		// (set) Token: 0x06000B61 RID: 2913
		[DispId(110)]
		MsoTriState WordWrap { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06000B62 RID: 2914
		// (set) Token: 0x06000B63 RID: 2915
		[DispId(111)]
		MsoAutoSize AutoSize { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06000B64 RID: 2916
		[DispId(112)]
		ThreeDFormat ThreeD { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06000B65 RID: 2917
		[DispId(113)]
		MsoTriState HasText { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06000B66 RID: 2918
		[DispId(114)]
		TextRange2 TextRange { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06000B67 RID: 2919
		[DispId(115)]
		TextColumn2 Column { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06000B68 RID: 2920
		[DispId(116)]
		Ruler2 Ruler { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000B69 RID: 2921
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteText();

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06000B6A RID: 2922
		// (set) Token: 0x06000B6B RID: 2923
		[DispId(118)]
		MsoTriState NoTextRotation { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
