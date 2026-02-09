using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000236 RID: 566
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024428-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _QueryTable
	{
		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x060030A6 RID: 12454
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x060030A7 RID: 12455
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x060030A8 RID: 12456
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x060030A9 RID: 12457
		// (set) Token: 0x060030AA RID: 12458
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x060030AB RID: 12459
		// (set) Token: 0x060030AC RID: 12460
		[DispId(1584)]
		bool FieldNames { [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x060030AD RID: 12461
		// (set) Token: 0x060030AE RID: 12462
		[DispId(1585)]
		bool RowNumbers { [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x060030AF RID: 12463
		// (set) Token: 0x060030B0 RID: 12464
		[DispId(1586)]
		bool FillAdjacentFormulas { [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x060030B1 RID: 12465
		// (set) Token: 0x060030B2 RID: 12466
		[DispId(695)]
		bool HasAutoFormat { [DispId(695)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(695)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x060030B3 RID: 12467
		// (set) Token: 0x060030B4 RID: 12468
		[DispId(1479)]
		bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x060030B5 RID: 12469
		[DispId(1587)]
		bool Refreshing { [DispId(1587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x060030B6 RID: 12470
		[DispId(1588)]
		bool FetchedRowOverflow { [DispId(1588)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x060030B7 RID: 12471
		// (set) Token: 0x060030B8 RID: 12472
		[DispId(1427)]
		bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060030B9 RID: 12473
		[DispId(1589)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x060030BA RID: 12474
		// (set) Token: 0x060030BB RID: 12475
		[DispId(1590)]
		XlCellInsertionMode RefreshStyle { [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x060030BC RID: 12476
		// (set) Token: 0x060030BD RID: 12477
		[DispId(1477)]
		bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x060030BE RID: 12478
		// (set) Token: 0x060030BF RID: 12479
		[DispId(1481)]
		bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x060030C0 RID: 12480
		[DispId(681)]
		Range Destination { [DispId(681)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x060030C1 RID: 12481
		// (set) Token: 0x060030C2 RID: 12482
		[DispId(1432)]
		object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x060030C3 RID: 12483
		// (set) Token: 0x060030C4 RID: 12484
		[DispId(1480)]
		object Sql { [TypeLibFunc(64)] [DispId(1480)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1480)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x060030C5 RID: 12485
		// (set) Token: 0x060030C6 RID: 12486
		[DispId(1591)]
		string PostText { [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x060030C7 RID: 12487
		[DispId(1592)]
		Range ResultRange { [DispId(1592)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060030C8 RID: 12488
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060030C9 RID: 12489
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery);

		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x060030CA RID: 12490
		[DispId(1593)]
		Parameters Parameters { [DispId(1593)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x060030CB RID: 12491
		// (set) Token: 0x060030CC RID: 12492
		[DispId(1165)]
		object Recordset { [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x060030CD RID: 12493
		// (set) Token: 0x060030CE RID: 12494
		[DispId(692)]
		bool SaveData { [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x060030CF RID: 12495
		// (set) Token: 0x060030D0 RID: 12496
		[DispId(1594)]
		bool TablesOnlyFromHTML { [DispId(1594)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1594)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x060030D1 RID: 12497
		// (set) Token: 0x060030D2 RID: 12498
		[DispId(1595)]
		bool EnableEditing { [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x060030D3 RID: 12499
		// (set) Token: 0x060030D4 RID: 12500
		[DispId(1855)]
		int TextFilePlatform { [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x060030D5 RID: 12501
		// (set) Token: 0x060030D6 RID: 12502
		[DispId(1856)]
		int TextFileStartRow { [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D3 RID: 6099
		// (get) Token: 0x060030D7 RID: 12503
		// (set) Token: 0x060030D8 RID: 12504
		[DispId(1857)]
		XlTextParsingType TextFileParseType { [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D4 RID: 6100
		// (get) Token: 0x060030D9 RID: 12505
		// (set) Token: 0x060030DA RID: 12506
		[DispId(1858)]
		XlTextQualifier TextFileTextQualifier { [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D5 RID: 6101
		// (get) Token: 0x060030DB RID: 12507
		// (set) Token: 0x060030DC RID: 12508
		[DispId(1859)]
		bool TextFileConsecutiveDelimiter { [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D6 RID: 6102
		// (get) Token: 0x060030DD RID: 12509
		// (set) Token: 0x060030DE RID: 12510
		[DispId(1860)]
		bool TextFileTabDelimiter { [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x060030DF RID: 12511
		// (set) Token: 0x060030E0 RID: 12512
		[DispId(1861)]
		bool TextFileSemicolonDelimiter { [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D8 RID: 6104
		// (get) Token: 0x060030E1 RID: 12513
		// (set) Token: 0x060030E2 RID: 12514
		[DispId(1862)]
		bool TextFileCommaDelimiter { [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x060030E3 RID: 12515
		// (set) Token: 0x060030E4 RID: 12516
		[DispId(1863)]
		bool TextFileSpaceDelimiter { [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017DA RID: 6106
		// (get) Token: 0x060030E5 RID: 12517
		// (set) Token: 0x060030E6 RID: 12518
		[DispId(1864)]
		string TextFileOtherDelimiter { [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x060030E7 RID: 12519
		// (set) Token: 0x060030E8 RID: 12520
		[DispId(1865)]
		object TextFileColumnDataTypes { [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x060030E9 RID: 12521
		// (set) Token: 0x060030EA RID: 12522
		[DispId(1866)]
		object TextFileFixedColumnWidths { [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x060030EB RID: 12523
		// (set) Token: 0x060030EC RID: 12524
		[DispId(1867)]
		bool PreserveColumnInfo { [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x060030ED RID: 12525
		// (set) Token: 0x060030EE RID: 12526
		[DispId(1500)]
		bool PreserveFormatting { [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x060030EF RID: 12527
		// (set) Token: 0x060030F0 RID: 12528
		[DispId(1868)]
		bool AdjustColumnWidth { [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E0 RID: 6112
		// (get) Token: 0x060030F1 RID: 12529
		// (set) Token: 0x060030F2 RID: 12530
		[DispId(1829)]
		object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017E1 RID: 6113
		// (get) Token: 0x060030F3 RID: 12531
		// (set) Token: 0x060030F4 RID: 12532
		[DispId(1830)]
		XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x060030F5 RID: 12533
		// (set) Token: 0x060030F6 RID: 12534
		[DispId(1869)]
		bool TextFilePromptOnRefresh { [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x060030F7 RID: 12535
		[DispId(1831)]
		XlQueryType QueryType { [DispId(1831)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x060030F8 RID: 12536
		// (set) Token: 0x060030F9 RID: 12537
		[DispId(1832)]
		bool MaintainConnection { [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x060030FA RID: 12538
		// (set) Token: 0x060030FB RID: 12539
		[DispId(1870)]
		string TextFileDecimalSeparator { [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x060030FC RID: 12540
		// (set) Token: 0x060030FD RID: 12541
		[DispId(1871)]
		string TextFileThousandsSeparator { [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x060030FE RID: 12542
		// (set) Token: 0x060030FF RID: 12543
		[DispId(1833)]
		int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003100 RID: 12544
		[DispId(1834)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x06003101 RID: 12545
		// (set) Token: 0x06003102 RID: 12546
		[DispId(1872)]
		XlWebSelectionType WebSelectionType { [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x06003103 RID: 12547
		// (set) Token: 0x06003104 RID: 12548
		[DispId(1873)]
		XlWebFormatting WebFormatting { [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x06003105 RID: 12549
		// (set) Token: 0x06003106 RID: 12550
		[DispId(1874)]
		string WebTables { [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x06003107 RID: 12551
		// (set) Token: 0x06003108 RID: 12552
		[DispId(1875)]
		bool WebPreFormattedTextToColumns { [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x06003109 RID: 12553
		// (set) Token: 0x0600310A RID: 12554
		[DispId(1876)]
		bool WebSingleBlockTextImport { [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x0600310B RID: 12555
		// (set) Token: 0x0600310C RID: 12556
		[DispId(1877)]
		bool WebDisableDateRecognition { [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x0600310D RID: 12557
		// (set) Token: 0x0600310E RID: 12558
		[DispId(1878)]
		bool WebConsecutiveDelimitersAsOne { [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x0600310F RID: 12559
		// (set) Token: 0x06003110 RID: 12560
		[DispId(2162)]
		bool WebDisableRedirections { [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x06003111 RID: 12561
		// (set) Token: 0x06003112 RID: 12562
		[DispId(2163)]
		object EditWebPage { [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x06003113 RID: 12563
		// (set) Token: 0x06003114 RID: 12564
		[DispId(2079)]
		string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x06003115 RID: 12565
		// (set) Token: 0x06003116 RID: 12566
		[DispId(2080)]
		string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x06003117 RID: 12567
		// (set) Token: 0x06003118 RID: 12568
		[DispId(2081)]
		XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x06003119 RID: 12569
		// (set) Token: 0x0600311A RID: 12570
		[DispId(2164)]
		bool TextFileTrailingMinusNumbers { [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600311B RID: 12571
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x0600311C RID: 12572
		[DispId(2257)]
		ListObject ListObject { [DispId(2257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x0600311D RID: 12573
		// (set) Token: 0x0600311E RID: 12574
		[DispId(2245)]
		XlTextVisualLayoutType TextFileVisualLayout { [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
