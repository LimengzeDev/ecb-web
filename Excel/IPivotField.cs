using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000103 RID: 259
	[DefaultMember("_Default")]
	[Guid("00020874-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotField
	{
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060009CD RID: 2509
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060009CE RID: 2510
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060009CF RID: 2511
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060009D0 RID: 2512
		// (set) Token: 0x060009D1 RID: 2513
		[DispId(316)]
		XlPivotFieldCalculation Calculation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060009D2 RID: 2514
		[DispId(736)]
		PivotField ChildField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060009D3 RID: 2515
		[DispId(730)]
		object ChildItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060009D4 RID: 2516
		// (set) Token: 0x060009D5 RID: 2517
		[DispId(738)]
		object CurrentPage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060009D6 RID: 2518
		[DispId(720)]
		Range DataRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060009D7 RID: 2519
		[DispId(722)]
		XlPivotFieldDataType DataType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060009D8 RID: 2520
		// (set) Token: 0x060009D9 RID: 2521
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060009DA RID: 2522
		// (set) Token: 0x060009DB RID: 2523
		[DispId(899)]
		XlConsolidationFunction Function { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060009DC RID: 2524
		[DispId(723)]
		object GroupLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060009DD RID: 2525
		[DispId(728)]
		object HiddenItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060009DE RID: 2526
		[DispId(719)]
		Range LabelRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060009DF RID: 2527
		// (set) Token: 0x060009E0 RID: 2528
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060009E1 RID: 2529
		// (set) Token: 0x060009E2 RID: 2530
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060009E3 RID: 2531
		// (set) Token: 0x060009E4 RID: 2532
		[DispId(134)]
		XlPivotFieldOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060009E5 RID: 2533
		// (set) Token: 0x060009E6 RID: 2534
		[DispId(452)]
		bool ShowAllItems { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060009E7 RID: 2535
		[DispId(732)]
		PivotField ParentField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060009E8 RID: 2536
		[DispId(729)]
		object ParentItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060009E9 RID: 2537
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PivotItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060009EA RID: 2538
		// (set) Token: 0x060009EB RID: 2539
		[DispId(133)]
		object Position { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060009EC RID: 2540
		[DispId(721)]
		string SourceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060009ED RID: 2541
		// (set) Token: 0x060009EE RID: 2542
		[DispId(733)]
		object Subtotals { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060009EF RID: 2543
		// (set) Token: 0x060009F0 RID: 2544
		[DispId(734)]
		object BaseField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060009F1 RID: 2545
		// (set) Token: 0x060009F2 RID: 2546
		[DispId(735)]
		object BaseItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060009F3 RID: 2547
		[DispId(724)]
		object TotalLevels { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060009F4 RID: 2548
		// (set) Token: 0x060009F5 RID: 2549
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060009F6 RID: 2550
		[DispId(727)]
		object VisibleItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060009F7 RID: 2551
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedItems CalculatedItems();

		// Token: 0x060009F8 RID: 2552
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060009F9 RID: 2553
		// (set) Token: 0x060009FA RID: 2554
		[DispId(1508)]
		bool DragToColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060009FB RID: 2555
		// (set) Token: 0x060009FC RID: 2556
		[DispId(1509)]
		bool DragToHide { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060009FD RID: 2557
		// (set) Token: 0x060009FE RID: 2558
		[DispId(1510)]
		bool DragToPage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060009FF RID: 2559
		// (set) Token: 0x06000A00 RID: 2560
		[DispId(1511)]
		bool DragToRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000A01 RID: 2561
		// (set) Token: 0x06000A02 RID: 2562
		[DispId(1844)]
		bool DragToData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000A03 RID: 2563
		// (set) Token: 0x06000A04 RID: 2564
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000A05 RID: 2565
		[DispId(1512)]
		bool IsCalculated { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000A06 RID: 2566
		[DispId(372)]
		int MemoryUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000A07 RID: 2567
		// (set) Token: 0x06000A08 RID: 2568
		[DispId(1513)]
		bool ServerBased { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A09 RID: 2569
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoSort([In] int Order, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x06000A0A RID: 2570
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoShow([In] int Type, [In] int Range, [In] int Count, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000A0B RID: 2571
		[DispId(1516)]
		int AutoSortOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000A0C RID: 2572
		[DispId(1517)]
		string AutoSortField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000A0D RID: 2573
		[DispId(1518)]
		int AutoShowType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000A0E RID: 2574
		[DispId(1519)]
		int AutoShowRange { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000A0F RID: 2575
		[DispId(1520)]
		int AutoShowCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000A10 RID: 2576
		[DispId(1521)]
		string AutoShowField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000A11 RID: 2577
		// (set) Token: 0x06000A12 RID: 2578
		[DispId(1845)]
		bool LayoutBlankLine { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000A13 RID: 2579
		// (set) Token: 0x06000A14 RID: 2580
		[DispId(1846)]
		XlSubtototalLocationType LayoutSubtotalLocation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000A15 RID: 2581
		// (set) Token: 0x06000A16 RID: 2582
		[DispId(1847)]
		bool LayoutPageBreak { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000A17 RID: 2583
		// (set) Token: 0x06000A18 RID: 2584
		[DispId(1848)]
		XlLayoutFormType LayoutForm { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000A19 RID: 2585
		// (set) Token: 0x06000A1A RID: 2586
		[DispId(1849)]
		string SubtotalName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000A1B RID: 2587
		// (set) Token: 0x06000A1C RID: 2588
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000A1D RID: 2589
		// (set) Token: 0x06000A1E RID: 2590
		[DispId(1850)]
		bool DrilledDown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000A1F RID: 2591
		[DispId(1851)]
		CubeField CubeField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000A20 RID: 2592
		// (set) Token: 0x06000A21 RID: 2593
		[DispId(1852)]
		string CurrentPageName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000A22 RID: 2594
		// (set) Token: 0x06000A23 RID: 2595
		[DispId(2084)]
		string StandardFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000A24 RID: 2596
		// (set) Token: 0x06000A25 RID: 2597
		[DispId(2139)]
		object HiddenItemsList { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000A26 RID: 2598
		// (set) Token: 0x06000A27 RID: 2599
		[DispId(2140)]
		bool DatabaseSort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000A28 RID: 2600
		[DispId(2141)]
		bool IsMemberProperty { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000A29 RID: 2601
		[DispId(2142)]
		PivotField PropertyParentField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000A2A RID: 2602
		// (set) Token: 0x06000A2B RID: 2603
		[DispId(2143)]
		int PropertyOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000A2C RID: 2604
		// (set) Token: 0x06000A2D RID: 2605
		[DispId(2144)]
		bool EnableItemSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000A2E RID: 2606
		// (set) Token: 0x06000A2F RID: 2607
		[DispId(2145)]
		object CurrentPageList { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000A30 RID: 2608
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddPageItem([MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ClearList);
	}
}
