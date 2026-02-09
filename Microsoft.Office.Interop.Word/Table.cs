using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E6 RID: 230
	[TypeLibType(4288)]
	[Guid("00020951-0000-0000-C000-000000000046")]
	[DefaultMember("Range")]
	[ComImport]
	public interface Table
	{
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000696 RID: 1686
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000697 RID: 1687
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000698 RID: 1688
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000699 RID: 1689
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600069A RID: 1690
		[DispId(100)]
		Columns Columns { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600069B RID: 1691
		[DispId(101)]
		Rows Rows { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600069C RID: 1692
		// (set) Token: 0x0600069D RID: 1693
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600069E RID: 1694
		[DispId(104)]
		Shading Shading { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x0600069F RID: 1695
		[DispId(105)]
		bool Uniform { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060006A0 RID: 1696
		[DispId(106)]
		int AutoFormatType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006A1 RID: 1697
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060006A2 RID: 1698
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060006A3 RID: 1699
		[TypeLibFunc(64)]
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x060006A4 RID: 1700
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x060006A5 RID: 1701
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x060006A6 RID: 1702
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x060006A7 RID: 1703
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateAutoFormat();

		// Token: 0x060006A8 RID: 1704
		[TypeLibFunc(64)]
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToTextOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator);

		// Token: 0x060006A9 RID: 1705
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Cell Cell([In] int Row, [In] int Column);

		// Token: 0x060006AA RID: 1706
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table Split([MarshalAs(UnmanagedType.Struct)] [In] ref object BeforeRow);

		// Token: 0x060006AB RID: 1707
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NestedTables);

		// Token: 0x060006AC RID: 1708
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFitBehavior([In] WdAutoFitBehavior Behavior);

		// Token: 0x060006AD RID: 1709
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060006AE RID: 1710
		[DispId(107)]
		Tables Tables { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060006AF RID: 1711
		[DispId(108)]
		int NestingLevel { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060006B0 RID: 1712
		// (set) Token: 0x060006B1 RID: 1713
		[DispId(109)]
		bool AllowPageBreaks { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060006B2 RID: 1714
		// (set) Token: 0x060006B3 RID: 1715
		[DispId(110)]
		bool AllowAutoFit { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060006B4 RID: 1716
		// (set) Token: 0x060006B5 RID: 1717
		[DispId(111)]
		float PreferredWidth { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060006B6 RID: 1718
		// (set) Token: 0x060006B7 RID: 1719
		[DispId(112)]
		WdPreferredWidthType PreferredWidthType { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060006B8 RID: 1720
		// (set) Token: 0x060006B9 RID: 1721
		[DispId(113)]
		float TopPadding { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060006BA RID: 1722
		// (set) Token: 0x060006BB RID: 1723
		[DispId(114)]
		float BottomPadding { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060006BC RID: 1724
		// (set) Token: 0x060006BD RID: 1725
		[DispId(115)]
		float LeftPadding { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060006BE RID: 1726
		// (set) Token: 0x060006BF RID: 1727
		[DispId(116)]
		float RightPadding { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060006C0 RID: 1728
		// (set) Token: 0x060006C1 RID: 1729
		[DispId(117)]
		float Spacing { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060006C2 RID: 1730
		// (set) Token: 0x060006C3 RID: 1731
		[DispId(118)]
		WdTableDirection TableDirection { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060006C4 RID: 1732
		// (set) Token: 0x060006C5 RID: 1733
		[DispId(119)]
		string ID { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060006C6 RID: 1734
		// (set) Token: 0x060006C7 RID: 1735
		[DispId(201)]
		object Style { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060006C8 RID: 1736
		// (set) Token: 0x060006C9 RID: 1737
		[DispId(202)]
		bool ApplyStyleHeadingRows { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060006CA RID: 1738
		// (set) Token: 0x060006CB RID: 1739
		[DispId(203)]
		bool ApplyStyleLastRow { [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060006CC RID: 1740
		// (set) Token: 0x060006CD RID: 1741
		[DispId(204)]
		bool ApplyStyleFirstColumn { [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060006CE RID: 1742
		// (set) Token: 0x060006CF RID: 1743
		[DispId(205)]
		bool ApplyStyleLastColumn { [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
