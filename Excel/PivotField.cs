using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001EC RID: 492
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[DefaultMember("_Default")]
	[Guid("00020874-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotField
	{
		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x060023E0 RID: 9184
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x060023E1 RID: 9185
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x060023E2 RID: 9186
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x060023E3 RID: 9187
		// (set) Token: 0x060023E4 RID: 9188
		[DispId(316)]
		XlPivotFieldCalculation Calculation { [DispId(316)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x060023E5 RID: 9189
		[DispId(736)]
		PivotField ChildField { [DispId(736)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x060023E6 RID: 9190
		[DispId(730)]
		object ChildItems { [DispId(730)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x060023E7 RID: 9191
		// (set) Token: 0x060023E8 RID: 9192
		[DispId(738)]
		object CurrentPage { [DispId(738)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(738)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x060023E9 RID: 9193
		[DispId(720)]
		Range DataRange { [DispId(720)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x060023EA RID: 9194
		[DispId(722)]
		XlPivotFieldDataType DataType { [DispId(722)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x060023EB RID: 9195
		// (set) Token: 0x060023EC RID: 9196
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x060023ED RID: 9197
		// (set) Token: 0x060023EE RID: 9198
		[DispId(899)]
		XlConsolidationFunction Function { [DispId(899)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(899)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x060023EF RID: 9199
		[DispId(723)]
		object GroupLevel { [DispId(723)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x060023F0 RID: 9200
		[DispId(728)]
		object HiddenItems { [DispId(728)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x060023F1 RID: 9201
		[DispId(719)]
		Range LabelRange { [DispId(719)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x060023F2 RID: 9202
		// (set) Token: 0x060023F3 RID: 9203
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x060023F4 RID: 9204
		// (set) Token: 0x060023F5 RID: 9205
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x060023F6 RID: 9206
		// (set) Token: 0x060023F7 RID: 9207
		[DispId(134)]
		XlPivotFieldOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x060023F8 RID: 9208
		// (set) Token: 0x060023F9 RID: 9209
		[DispId(452)]
		bool ShowAllItems { [DispId(452)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x060023FA RID: 9210
		[DispId(732)]
		PivotField ParentField { [DispId(732)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x060023FB RID: 9211
		[DispId(729)]
		object ParentItems { [DispId(729)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060023FC RID: 9212
		[DispId(737)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PivotItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x060023FD RID: 9213
		// (set) Token: 0x060023FE RID: 9214
		[DispId(133)]
		object Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x060023FF RID: 9215
		[DispId(721)]
		string SourceName { [DispId(721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06002400 RID: 9216
		// (set) Token: 0x06002401 RID: 9217
		[DispId(733)]
		object Subtotals { [DispId(733)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(733)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06002402 RID: 9218
		// (set) Token: 0x06002403 RID: 9219
		[DispId(734)]
		object BaseField { [DispId(734)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(734)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06002404 RID: 9220
		// (set) Token: 0x06002405 RID: 9221
		[DispId(735)]
		object BaseItem { [DispId(735)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(735)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06002406 RID: 9222
		[DispId(724)]
		object TotalLevels { [DispId(724)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06002407 RID: 9223
		// (set) Token: 0x06002408 RID: 9224
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06002409 RID: 9225
		[DispId(727)]
		object VisibleItems { [DispId(727)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x0600240A RID: 9226
		[DispId(1507)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedItems CalculatedItems();

		// Token: 0x0600240B RID: 9227
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x0600240C RID: 9228
		// (set) Token: 0x0600240D RID: 9229
		[DispId(1508)]
		bool DragToColumn { [DispId(1508)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1508)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x0600240E RID: 9230
		// (set) Token: 0x0600240F RID: 9231
		[DispId(1509)]
		bool DragToHide { [DispId(1509)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1509)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06002410 RID: 9232
		// (set) Token: 0x06002411 RID: 9233
		[DispId(1510)]
		bool DragToPage { [DispId(1510)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1510)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06002412 RID: 9234
		// (set) Token: 0x06002413 RID: 9235
		[DispId(1511)]
		bool DragToRow { [DispId(1511)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1511)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06002414 RID: 9236
		// (set) Token: 0x06002415 RID: 9237
		[DispId(1844)]
		bool DragToData { [DispId(1844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06002416 RID: 9238
		// (set) Token: 0x06002417 RID: 9239
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06002418 RID: 9240
		[DispId(1512)]
		bool IsCalculated { [DispId(1512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06002419 RID: 9241
		[DispId(372)]
		int MemoryUsed { [DispId(372)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x0600241A RID: 9242
		// (set) Token: 0x0600241B RID: 9243
		[DispId(1513)]
		bool ServerBased { [DispId(1513)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1513)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600241C RID: 9244
		[DispId(1514)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AutoSort([In] int Order, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x0600241D RID: 9245
		[DispId(1515)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AutoShow([In] int Type, [In] int Range, [In] int Count, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x0600241E RID: 9246
		[DispId(1516)]
		int AutoSortOrder { [DispId(1516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x0600241F RID: 9247
		[DispId(1517)]
		string AutoSortField { [DispId(1517)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06002420 RID: 9248
		[DispId(1518)]
		int AutoShowType { [DispId(1518)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06002421 RID: 9249
		[DispId(1519)]
		int AutoShowRange { [DispId(1519)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06002422 RID: 9250
		[DispId(1520)]
		int AutoShowCount { [DispId(1520)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06002423 RID: 9251
		[DispId(1521)]
		string AutoShowField { [DispId(1521)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06002424 RID: 9252
		// (set) Token: 0x06002425 RID: 9253
		[DispId(1845)]
		bool LayoutBlankLine { [DispId(1845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06002426 RID: 9254
		// (set) Token: 0x06002427 RID: 9255
		[DispId(1846)]
		XlSubtototalLocationType LayoutSubtotalLocation { [DispId(1846)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1846)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06002428 RID: 9256
		// (set) Token: 0x06002429 RID: 9257
		[DispId(1847)]
		bool LayoutPageBreak { [DispId(1847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x0600242A RID: 9258
		// (set) Token: 0x0600242B RID: 9259
		[DispId(1848)]
		XlLayoutFormType LayoutForm { [DispId(1848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x0600242C RID: 9260
		// (set) Token: 0x0600242D RID: 9261
		[DispId(1849)]
		string SubtotalName { [DispId(1849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x0600242E RID: 9262
		// (set) Token: 0x0600242F RID: 9263
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06002430 RID: 9264
		// (set) Token: 0x06002431 RID: 9265
		[DispId(1850)]
		bool DrilledDown { [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06002432 RID: 9266
		[DispId(1851)]
		CubeField CubeField { [DispId(1851)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06002433 RID: 9267
		// (set) Token: 0x06002434 RID: 9268
		[DispId(1852)]
		string CurrentPageName { [DispId(1852)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1852)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06002435 RID: 9269
		// (set) Token: 0x06002436 RID: 9270
		[DispId(2084)]
		string StandardFormula { [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06002437 RID: 9271
		// (set) Token: 0x06002438 RID: 9272
		[DispId(2139)]
		object HiddenItemsList { [DispId(2139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06002439 RID: 9273
		// (set) Token: 0x0600243A RID: 9274
		[DispId(2140)]
		bool DatabaseSort { [DispId(2140)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2140)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x0600243B RID: 9275
		[DispId(2141)]
		bool IsMemberProperty { [DispId(2141)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x0600243C RID: 9276
		[DispId(2142)]
		PivotField PropertyParentField { [DispId(2142)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x0600243D RID: 9277
		// (set) Token: 0x0600243E RID: 9278
		[DispId(2143)]
		int PropertyOrder { [DispId(2143)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2143)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x0600243F RID: 9279
		// (set) Token: 0x06002440 RID: 9280
		[DispId(2144)]
		bool EnableItemSelection { [DispId(2144)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2144)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06002441 RID: 9281
		// (set) Token: 0x06002442 RID: 9282
		[DispId(2145)]
		object CurrentPageList { [DispId(2145)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2145)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002443 RID: 9283
		[DispId(2146)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddPageItem([MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ClearList);
	}
}
