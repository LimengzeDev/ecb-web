using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E9 RID: 233
	[Guid("0002094E-0000-0000-C000-000000000046")]
	[DefaultMember("Range")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Cell
	{
		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600070D RID: 1805
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600070E RID: 1806
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600070F RID: 1807
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000710 RID: 1808
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000711 RID: 1809
		[DispId(4)]
		int RowIndex { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000712 RID: 1810
		[DispId(5)]
		int ColumnIndex { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000713 RID: 1811
		// (set) Token: 0x06000714 RID: 1812
		[DispId(6)]
		float Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000715 RID: 1813
		// (set) Token: 0x06000716 RID: 1814
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000717 RID: 1815
		// (set) Token: 0x06000718 RID: 1816
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000719 RID: 1817
		// (set) Token: 0x0600071A RID: 1818
		[DispId(1104)]
		WdCellVerticalAlignment VerticalAlignment { [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x0600071B RID: 1819
		[DispId(101)]
		Column Column { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x0600071C RID: 1820
		[DispId(102)]
		Row Row { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x0600071D RID: 1821
		[DispId(103)]
		Cell Next { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x0600071E RID: 1822
		[DispId(104)]
		Cell Previous { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600071F RID: 1823
		[DispId(105)]
		Shading Shading { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000720 RID: 1824
		// (set) Token: 0x06000721 RID: 1825
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06000722 RID: 1826
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000723 RID: 1827
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x06000724 RID: 1828
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Formula([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumFormat);

		// Token: 0x06000725 RID: 1829
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x06000726 RID: 1830
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([MarshalAs(UnmanagedType.Struct)] [In] ref object RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x06000727 RID: 1831
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Interface)] [In] Cell MergeTo);

		// Token: 0x06000728 RID: 1832
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns);

		// Token: 0x06000729 RID: 1833
		[DispId(206)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoSum();

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x0600072A RID: 1834
		[DispId(106)]
		Tables Tables { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x0600072B RID: 1835
		[DispId(107)]
		int NestingLevel { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x0600072C RID: 1836
		// (set) Token: 0x0600072D RID: 1837
		[DispId(108)]
		bool WordWrap { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x0600072E RID: 1838
		// (set) Token: 0x0600072F RID: 1839
		[DispId(109)]
		float PreferredWidth { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000730 RID: 1840
		// (set) Token: 0x06000731 RID: 1841
		[DispId(110)]
		bool FitText { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000732 RID: 1842
		// (set) Token: 0x06000733 RID: 1843
		[DispId(111)]
		float TopPadding { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000734 RID: 1844
		// (set) Token: 0x06000735 RID: 1845
		[DispId(112)]
		float BottomPadding { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000736 RID: 1846
		// (set) Token: 0x06000737 RID: 1847
		[DispId(113)]
		float LeftPadding { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000738 RID: 1848
		// (set) Token: 0x06000739 RID: 1849
		[DispId(114)]
		float RightPadding { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x0600073A RID: 1850
		// (set) Token: 0x0600073B RID: 1851
		[DispId(115)]
		string ID { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x0600073C RID: 1852
		// (set) Token: 0x0600073D RID: 1853
		[DispId(116)]
		WdPreferredWidthType PreferredWidthType { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
