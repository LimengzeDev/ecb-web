using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200014D RID: 333
	[Guid("00024428-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface _IQueryTable
	{
		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001693 RID: 5779
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06001694 RID: 5780
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06001695 RID: 5781
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06001696 RID: 5782
		// (set) Token: 0x06001697 RID: 5783
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06001698 RID: 5784
		// (set) Token: 0x06001699 RID: 5785
		[DispId(1584)]
		bool FieldNames { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x0600169A RID: 5786
		// (set) Token: 0x0600169B RID: 5787
		[DispId(1585)]
		bool RowNumbers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x0600169C RID: 5788
		// (set) Token: 0x0600169D RID: 5789
		[DispId(1586)]
		bool FillAdjacentFormulas { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x0600169E RID: 5790
		// (set) Token: 0x0600169F RID: 5791
		[DispId(695)]
		bool HasAutoFormat { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x060016A0 RID: 5792
		// (set) Token: 0x060016A1 RID: 5793
		[DispId(1479)]
		bool RefreshOnFileOpen { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x060016A2 RID: 5794
		[DispId(1587)]
		bool Refreshing { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x060016A3 RID: 5795
		[DispId(1588)]
		bool FetchedRowOverflow { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x060016A4 RID: 5796
		// (set) Token: 0x060016A5 RID: 5797
		[DispId(1427)]
		bool BackgroundQuery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060016A6 RID: 5798
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x060016A7 RID: 5799
		// (set) Token: 0x060016A8 RID: 5800
		[DispId(1590)]
		XlCellInsertionMode RefreshStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x060016A9 RID: 5801
		// (set) Token: 0x060016AA RID: 5802
		[DispId(1477)]
		bool EnableRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x060016AB RID: 5803
		// (set) Token: 0x060016AC RID: 5804
		[DispId(1481)]
		bool SavePassword { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x060016AD RID: 5805
		[DispId(681)]
		Range Destination { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x060016AE RID: 5806
		// (set) Token: 0x060016AF RID: 5807
		[DispId(1432)]
		object Connection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x060016B0 RID: 5808
		// (set) Token: 0x060016B1 RID: 5809
		[DispId(1480)]
		object Sql { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x060016B2 RID: 5810
		// (set) Token: 0x060016B3 RID: 5811
		[DispId(1591)]
		string PostText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x060016B4 RID: 5812
		[DispId(1592)]
		Range ResultRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016B5 RID: 5813
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060016B6 RID: 5814
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery);

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x060016B7 RID: 5815
		[DispId(1593)]
		Parameters Parameters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x060016B8 RID: 5816
		// (set) Token: 0x060016B9 RID: 5817
		[DispId(1165)]
		object Recordset { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x060016BA RID: 5818
		// (set) Token: 0x060016BB RID: 5819
		[DispId(692)]
		bool SaveData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x060016BC RID: 5820
		// (set) Token: 0x060016BD RID: 5821
		[DispId(1594)]
		bool TablesOnlyFromHTML { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x060016BE RID: 5822
		// (set) Token: 0x060016BF RID: 5823
		[DispId(1595)]
		bool EnableEditing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x060016C0 RID: 5824
		// (set) Token: 0x060016C1 RID: 5825
		[DispId(1855)]
		int TextFilePlatform { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x060016C2 RID: 5826
		// (set) Token: 0x060016C3 RID: 5827
		[DispId(1856)]
		int TextFileStartRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x060016C4 RID: 5828
		// (set) Token: 0x060016C5 RID: 5829
		[DispId(1857)]
		XlTextParsingType TextFileParseType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x060016C6 RID: 5830
		// (set) Token: 0x060016C7 RID: 5831
		[DispId(1858)]
		XlTextQualifier TextFileTextQualifier { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x060016C8 RID: 5832
		// (set) Token: 0x060016C9 RID: 5833
		[DispId(1859)]
		bool TextFileConsecutiveDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x060016CA RID: 5834
		// (set) Token: 0x060016CB RID: 5835
		[DispId(1860)]
		bool TextFileTabDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x060016CC RID: 5836
		// (set) Token: 0x060016CD RID: 5837
		[DispId(1861)]
		bool TextFileSemicolonDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x060016CE RID: 5838
		// (set) Token: 0x060016CF RID: 5839
		[DispId(1862)]
		bool TextFileCommaDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x060016D0 RID: 5840
		// (set) Token: 0x060016D1 RID: 5841
		[DispId(1863)]
		bool TextFileSpaceDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x060016D2 RID: 5842
		// (set) Token: 0x060016D3 RID: 5843
		[DispId(1864)]
		string TextFileOtherDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x060016D4 RID: 5844
		// (set) Token: 0x060016D5 RID: 5845
		[DispId(1865)]
		object TextFileColumnDataTypes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x060016D6 RID: 5846
		// (set) Token: 0x060016D7 RID: 5847
		[DispId(1866)]
		object TextFileFixedColumnWidths { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x060016D8 RID: 5848
		// (set) Token: 0x060016D9 RID: 5849
		[DispId(1867)]
		bool PreserveColumnInfo { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x060016DA RID: 5850
		// (set) Token: 0x060016DB RID: 5851
		[DispId(1500)]
		bool PreserveFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x060016DC RID: 5852
		// (set) Token: 0x060016DD RID: 5853
		[DispId(1868)]
		bool AdjustColumnWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x060016DE RID: 5854
		// (set) Token: 0x060016DF RID: 5855
		[DispId(1829)]
		object CommandText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060016E0 RID: 5856
		// (set) Token: 0x060016E1 RID: 5857
		[DispId(1830)]
		XlCmdType CommandType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x060016E2 RID: 5858
		// (set) Token: 0x060016E3 RID: 5859
		[DispId(1869)]
		bool TextFilePromptOnRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x060016E4 RID: 5860
		[DispId(1831)]
		XlQueryType QueryType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060016E5 RID: 5861
		// (set) Token: 0x060016E6 RID: 5862
		[DispId(1832)]
		bool MaintainConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060016E7 RID: 5863
		// (set) Token: 0x060016E8 RID: 5864
		[DispId(1870)]
		string TextFileDecimalSeparator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060016E9 RID: 5865
		// (set) Token: 0x060016EA RID: 5866
		[DispId(1871)]
		string TextFileThousandsSeparator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060016EB RID: 5867
		// (set) Token: 0x060016EC RID: 5868
		[DispId(1833)]
		int RefreshPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060016ED RID: 5869
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060016EE RID: 5870
		// (set) Token: 0x060016EF RID: 5871
		[DispId(1872)]
		XlWebSelectionType WebSelectionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060016F0 RID: 5872
		// (set) Token: 0x060016F1 RID: 5873
		[DispId(1873)]
		XlWebFormatting WebFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060016F2 RID: 5874
		// (set) Token: 0x060016F3 RID: 5875
		[DispId(1874)]
		string WebTables { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060016F4 RID: 5876
		// (set) Token: 0x060016F5 RID: 5877
		[DispId(1875)]
		bool WebPreFormattedTextToColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060016F6 RID: 5878
		// (set) Token: 0x060016F7 RID: 5879
		[DispId(1876)]
		bool WebSingleBlockTextImport { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060016F8 RID: 5880
		// (set) Token: 0x060016F9 RID: 5881
		[DispId(1877)]
		bool WebDisableDateRecognition { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060016FA RID: 5882
		// (set) Token: 0x060016FB RID: 5883
		[DispId(1878)]
		bool WebConsecutiveDelimitersAsOne { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060016FC RID: 5884
		// (set) Token: 0x060016FD RID: 5885
		[DispId(2162)]
		bool WebDisableRedirections { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060016FE RID: 5886
		// (set) Token: 0x060016FF RID: 5887
		[DispId(2163)]
		object EditWebPage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06001700 RID: 5888
		// (set) Token: 0x06001701 RID: 5889
		[DispId(2079)]
		string SourceConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06001702 RID: 5890
		// (set) Token: 0x06001703 RID: 5891
		[DispId(2080)]
		string SourceDataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06001704 RID: 5892
		// (set) Token: 0x06001705 RID: 5893
		[DispId(2081)]
		XlRobustConnect RobustConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06001706 RID: 5894
		// (set) Token: 0x06001707 RID: 5895
		[DispId(2164)]
		bool TextFileTrailingMinusNumbers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001708 RID: 5896
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06001709 RID: 5897
		[DispId(2257)]
		ListObject ListObject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x0600170A RID: 5898
		// (set) Token: 0x0600170B RID: 5899
		[DispId(2245)]
		XlTextVisualLayoutType TextFileVisualLayout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
