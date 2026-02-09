using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000127 RID: 295
	[TypeLibType(4288)]
	[Guid("00020971-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PageSetup
	{
		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06000B7F RID: 2943
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06000B80 RID: 2944
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06000B81 RID: 2945
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06000B82 RID: 2946
		// (set) Token: 0x06000B83 RID: 2947
		[DispId(100)]
		float TopMargin { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06000B84 RID: 2948
		// (set) Token: 0x06000B85 RID: 2949
		[DispId(101)]
		float BottomMargin { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06000B86 RID: 2950
		// (set) Token: 0x06000B87 RID: 2951
		[DispId(102)]
		float LeftMargin { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06000B88 RID: 2952
		// (set) Token: 0x06000B89 RID: 2953
		[DispId(103)]
		float RightMargin { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06000B8A RID: 2954
		// (set) Token: 0x06000B8B RID: 2955
		[DispId(104)]
		float Gutter { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06000B8C RID: 2956
		// (set) Token: 0x06000B8D RID: 2957
		[DispId(105)]
		float PageWidth { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06000B8E RID: 2958
		// (set) Token: 0x06000B8F RID: 2959
		[DispId(106)]
		float PageHeight { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06000B90 RID: 2960
		// (set) Token: 0x06000B91 RID: 2961
		[DispId(107)]
		WdOrientation Orientation { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06000B92 RID: 2962
		// (set) Token: 0x06000B93 RID: 2963
		[DispId(108)]
		WdPaperTray FirstPageTray { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06000B94 RID: 2964
		// (set) Token: 0x06000B95 RID: 2965
		[DispId(109)]
		WdPaperTray OtherPagesTray { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06000B96 RID: 2966
		// (set) Token: 0x06000B97 RID: 2967
		[DispId(110)]
		WdVerticalAlignment VerticalAlignment { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06000B98 RID: 2968
		// (set) Token: 0x06000B99 RID: 2969
		[DispId(111)]
		int MirrorMargins { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06000B9A RID: 2970
		// (set) Token: 0x06000B9B RID: 2971
		[DispId(112)]
		float HeaderDistance { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06000B9C RID: 2972
		// (set) Token: 0x06000B9D RID: 2973
		[DispId(113)]
		float FooterDistance { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000B9E RID: 2974
		// (set) Token: 0x06000B9F RID: 2975
		[DispId(114)]
		WdSectionStart SectionStart { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000BA0 RID: 2976
		// (set) Token: 0x06000BA1 RID: 2977
		[DispId(115)]
		int OddAndEvenPagesHeaderFooter { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000BA2 RID: 2978
		// (set) Token: 0x06000BA3 RID: 2979
		[DispId(116)]
		int DifferentFirstPageHeaderFooter { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000BA4 RID: 2980
		// (set) Token: 0x06000BA5 RID: 2981
		[DispId(117)]
		int SuppressEndnotes { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000BA6 RID: 2982
		// (set) Token: 0x06000BA7 RID: 2983
		[DispId(118)]
		LineNumbering LineNumbering { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000BA8 RID: 2984
		// (set) Token: 0x06000BA9 RID: 2985
		[DispId(119)]
		TextColumns TextColumns { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000BAA RID: 2986
		// (set) Token: 0x06000BAB RID: 2987
		[DispId(120)]
		WdPaperSize PaperSize { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000BAC RID: 2988
		// (set) Token: 0x06000BAD RID: 2989
		[DispId(121)]
		bool TwoPagesOnOne { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000BAE RID: 2990
		// (set) Token: 0x06000BAF RID: 2991
		[DispId(122)]
		bool GutterOnTop { [DispId(122)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000BB0 RID: 2992
		// (set) Token: 0x06000BB1 RID: 2993
		[DispId(123)]
		float CharsLine { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06000BB2 RID: 2994
		// (set) Token: 0x06000BB3 RID: 2995
		[DispId(124)]
		float LinesPage { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06000BB4 RID: 2996
		// (set) Token: 0x06000BB5 RID: 2997
		[DispId(128)]
		bool ShowGrid { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BB6 RID: 2998
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TogglePortrait();

		// Token: 0x06000BB7 RID: 2999
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAsTemplateDefault();

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06000BB8 RID: 3000
		// (set) Token: 0x06000BB9 RID: 3001
		[DispId(129)]
		WdGutterStyleOld GutterStyle { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000BBA RID: 3002
		// (set) Token: 0x06000BBB RID: 3003
		[DispId(130)]
		WdSectionDirection SectionDirection { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000BBC RID: 3004
		// (set) Token: 0x06000BBD RID: 3005
		[DispId(131)]
		WdLayoutMode LayoutMode { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000BBE RID: 3006
		// (set) Token: 0x06000BBF RID: 3007
		[DispId(1222)]
		WdGutterStyle GutterPos { [DispId(1222)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1222)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06000BC0 RID: 3008
		// (set) Token: 0x06000BC1 RID: 3009
		[DispId(1223)]
		bool BookFoldPrinting { [DispId(1223)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1223)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06000BC2 RID: 3010
		// (set) Token: 0x06000BC3 RID: 3011
		[DispId(1224)]
		bool BookFoldRevPrinting { [DispId(1224)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1224)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06000BC4 RID: 3012
		// (set) Token: 0x06000BC5 RID: 3013
		[DispId(1225)]
		int BookFoldPrintingSheets { [DispId(1225)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1225)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
