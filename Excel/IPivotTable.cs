using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000101 RID: 257
	[Guid("00020872-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotTable
	{
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000944 RID: 2372
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000945 RID: 2373
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000946 RID: 2374
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000947 RID: 2375
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToTable);

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000948 RID: 2376
		[DispId(713)]
		object ColumnFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000949 RID: 2377
		// (set) Token: 0x0600094A RID: 2378
		[DispId(694)]
		bool ColumnGrand { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600094B RID: 2379
		[DispId(702)]
		Range ColumnRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600094C RID: 2380
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPages([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageField);

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600094D RID: 2381
		[DispId(705)]
		Range DataBodyRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600094E RID: 2382
		[DispId(715)]
		object DataFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600094F RID: 2383
		[DispId(704)]
		Range DataLabelRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000950 RID: 2384
		// (set) Token: 0x06000951 RID: 2385
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000952 RID: 2386
		// (set) Token: 0x06000953 RID: 2387
		[DispId(695)]
		bool HasAutoFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000954 RID: 2388
		[DispId(711)]
		object HiddenFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000955 RID: 2389
		// (set) Token: 0x06000956 RID: 2390
		[DispId(698)]
		string InnerDetail { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000957 RID: 2391
		// (set) Token: 0x06000958 RID: 2392
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000959 RID: 2393
		[DispId(714)]
		object PageFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x0600095A RID: 2394
		[DispId(703)]
		Range PageRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600095B RID: 2395
		[DispId(1482)]
		Range PageRangeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600095C RID: 2396
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PivotFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600095D RID: 2397
		[DispId(696)]
		DateTime RefreshDate { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600095E RID: 2398
		[DispId(697)]
		string RefreshName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600095F RID: 2399
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool RefreshTable();

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000960 RID: 2400
		[DispId(712)]
		object RowFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000961 RID: 2401
		// (set) Token: 0x06000962 RID: 2402
		[DispId(693)]
		bool RowGrand { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000963 RID: 2403
		[DispId(701)]
		Range RowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000964 RID: 2404
		// (set) Token: 0x06000965 RID: 2405
		[DispId(692)]
		bool SaveData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000966 RID: 2406
		// (set) Token: 0x06000967 RID: 2407
		[DispId(686)]
		object SourceData { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000968 RID: 2408
		[DispId(699)]
		Range TableRange1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000969 RID: 2409
		[DispId(700)]
		Range TableRange2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600096A RID: 2410
		// (set) Token: 0x0600096B RID: 2411
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600096C RID: 2412
		[DispId(710)]
		object VisibleFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600096D RID: 2413
		// (set) Token: 0x0600096E RID: 2414
		[DispId(1483)]
		int CacheIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600096F RID: 2415
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedFields CalculatedFields();

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000970 RID: 2416
		// (set) Token: 0x06000971 RID: 2417
		[DispId(1485)]
		bool DisplayErrorString { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000972 RID: 2418
		// (set) Token: 0x06000973 RID: 2419
		[DispId(1486)]
		bool DisplayNullString { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000974 RID: 2420
		// (set) Token: 0x06000975 RID: 2421
		[DispId(1487)]
		bool EnableDrilldown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000976 RID: 2422
		// (set) Token: 0x06000977 RID: 2423
		[DispId(1488)]
		bool EnableFieldDialog { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000978 RID: 2424
		// (set) Token: 0x06000979 RID: 2425
		[DispId(1489)]
		bool EnableWizard { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600097A RID: 2426
		// (set) Token: 0x0600097B RID: 2427
		[DispId(1490)]
		string ErrorString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600097C RID: 2428
		[MethodImpl(MethodImplOptions.InternalCall)]
		double GetData([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x0600097D RID: 2429
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListFormulas();

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600097E RID: 2430
		// (set) Token: 0x0600097F RID: 2431
		[DispId(1493)]
		bool ManualUpdate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000980 RID: 2432
		// (set) Token: 0x06000981 RID: 2433
		[DispId(1494)]
		bool MergeLabels { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000982 RID: 2434
		// (set) Token: 0x06000983 RID: 2435
		[DispId(1495)]
		string NullString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000984 RID: 2436
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache PivotCache();

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000985 RID: 2437
		[DispId(1497)]
		PivotFormulas PivotFormulas { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000986 RID: 2438
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000987 RID: 2439
		// (set) Token: 0x06000988 RID: 2440
		[DispId(1498)]
		bool SubtotalHiddenPageItems { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000989 RID: 2441
		// (set) Token: 0x0600098A RID: 2442
		[DispId(1429)]
		int PageFieldOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600098B RID: 2443
		// (set) Token: 0x0600098C RID: 2444
		[DispId(1499)]
		string PageFieldStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600098D RID: 2445
		// (set) Token: 0x0600098E RID: 2446
		[DispId(1430)]
		int PageFieldWrapCount { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600098F RID: 2447
		// (set) Token: 0x06000990 RID: 2448
		[DispId(1500)]
		bool PreserveFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000991 RID: 2449
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel);

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000992 RID: 2450
		// (set) Token: 0x06000993 RID: 2451
		[DispId(1502)]
		string PivotSelection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000994 RID: 2452
		// (set) Token: 0x06000995 RID: 2453
		[DispId(1503)]
		XlPTSelectionMode SelectionMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000996 RID: 2454
		// (set) Token: 0x06000997 RID: 2455
		[DispId(1504)]
		string TableStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000998 RID: 2456
		// (set) Token: 0x06000999 RID: 2457
		[DispId(1505)]
		string Tag { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600099A RID: 2458
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600099B RID: 2459
		// (set) Token: 0x0600099C RID: 2460
		[DispId(1506)]
		string VacatedStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600099D RID: 2461
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Format([In] XlPivotFormatType Format);

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x0600099E RID: 2462
		// (set) Token: 0x0600099F RID: 2463
		[DispId(1838)]
		bool PrintTitles { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060009A0 RID: 2464
		[DispId(1839)]
		CubeFields CubeFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060009A1 RID: 2465
		// (set) Token: 0x060009A2 RID: 2466
		[DispId(1840)]
		string GrandTotalName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x060009A3 RID: 2467
		// (set) Token: 0x060009A4 RID: 2468
		[DispId(1841)]
		bool SmallGrid { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060009A5 RID: 2469
		// (set) Token: 0x060009A6 RID: 2470
		[DispId(1842)]
		bool RepeatItemsOnEachPrintedPage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060009A7 RID: 2471
		// (set) Token: 0x060009A8 RID: 2472
		[DispId(1843)]
		bool TotalsAnnotation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009A9 RID: 2473
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseStandardName);

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x060009AA RID: 2474
		// (set) Token: 0x060009AB RID: 2475
		[DispId(2089)]
		string PivotSelectionStandard { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060009AC RID: 2476
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GetPivotData([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item14);

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060009AD RID: 2477
		[DispId(2120)]
		PivotField DataPivotField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x060009AE RID: 2478
		// (set) Token: 0x060009AF RID: 2479
		[DispId(2121)]
		bool EnableDataValueEditing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009B0 RID: 2480
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotField AddDataField([MarshalAs(UnmanagedType.IDispatch)] [In] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function);

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x060009B1 RID: 2481
		[DispId(2123)]
		string MDX { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x060009B2 RID: 2482
		// (set) Token: 0x060009B3 RID: 2483
		[DispId(2124)]
		bool ViewCalculatedMembers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x060009B4 RID: 2484
		[DispId(2125)]
		CalculatedMembers CalculatedMembers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x060009B5 RID: 2485
		// (set) Token: 0x060009B6 RID: 2486
		[DispId(2126)]
		bool DisplayImmediateItems { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009B7 RID: 2487
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy15([MarshalAs(UnmanagedType.Struct)] [In] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x060009B8 RID: 2488
		// (set) Token: 0x060009B9 RID: 2489
		[DispId(2128)]
		bool EnableFieldList { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060009BA RID: 2490
		// (set) Token: 0x060009BB RID: 2491
		[DispId(2129)]
		bool VisualTotals { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x060009BC RID: 2492
		// (set) Token: 0x060009BD RID: 2493
		[DispId(2130)]
		bool ShowPageMultipleItemLabel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060009BE RID: 2494
		[DispId(392)]
		XlPivotTableVersionList Version { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060009BF RID: 2495
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CreateCubeFile([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Measures, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Levels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Members, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Properties);

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060009C0 RID: 2496
		// (set) Token: 0x060009C1 RID: 2497
		[DispId(2136)]
		bool DisplayEmptyRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060009C2 RID: 2498
		// (set) Token: 0x060009C3 RID: 2499
		[DispId(2137)]
		bool DisplayEmptyColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060009C4 RID: 2500
		// (set) Token: 0x060009C5 RID: 2501
		[DispId(2138)]
		bool ShowCellBackgroundFromOLAP { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
