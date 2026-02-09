using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020000E6 RID: 230
	[Guid("000208D8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Worksheet
	{
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060005AF RID: 1455
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060005B0 RID: 1456
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060005B1 RID: 1457
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060005B2 RID: 1458
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060005B3 RID: 1459
		[LCIDConversion(2)]
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x060005B4 RID: 1460
		[LCIDConversion(0)]
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060005B5 RID: 1461
		[DispId(1373)]
		string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060005B6 RID: 1462
		// (set) Token: 0x060005B7 RID: 1463
		[DispId(-2147418112)]
		string _CodeName { [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060005B8 RID: 1464
		[DispId(486)]
		int Index { [LCIDConversion(0)] [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005B9 RID: 1465
		[DispId(637)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060005BA RID: 1466
		// (set) Token: 0x060005BB RID: 1467
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060005BC RID: 1468
		[DispId(502)]
		object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060005BD RID: 1469
		// (set) Token: 0x060005BE RID: 1470
		[DispId(628)]
		string OnDoubleClick { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(628)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(628)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060005BF RID: 1471
		// (set) Token: 0x060005C0 RID: 1472
		[DispId(1031)]
		string OnSheetActivate { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060005C1 RID: 1473
		// (set) Token: 0x060005C2 RID: 1474
		[DispId(1081)]
		string OnSheetDeactivate { [DispId(1081)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1081)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060005C3 RID: 1475
		[DispId(998)]
		PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060005C4 RID: 1476
		[DispId(503)]
		object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060005C5 RID: 1477
		[TypeLibFunc(1088)]
		[DispId(905)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x060005C6 RID: 1478
		[DispId(281)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x060005C7 RID: 1479
		[DispId(282)]
		[LCIDConversion(5)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060005C8 RID: 1480
		[DispId(292)]
		bool ProtectContents { [DispId(292)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060005C9 RID: 1481
		[DispId(293)]
		bool ProtectDrawingObjects { [LCIDConversion(0)] [DispId(293)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060005CA RID: 1482
		[DispId(1159)]
		bool ProtectionMode { [LCIDConversion(0)] [DispId(1159)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060005CB RID: 1483
		[DispId(294)]
		bool ProtectScenarios { [DispId(294)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005CC RID: 1484
		[TypeLibFunc(1088)]
		[DispId(284)]
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x060005CD RID: 1485
		[DispId(235)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060005CE RID: 1486
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060005CF RID: 1487
		// (set) Token: 0x060005D0 RID: 1488
		[DispId(558)]
		XlSheetVisibility Visible { [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060005D1 RID: 1489
		[DispId(1377)]
		Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060005D2 RID: 1490
		// (set) Token: 0x060005D3 RID: 1491
		[DispId(401)]
		bool TransitionExpEval { [TypeLibFunc(1024)] [LCIDConversion(0)] [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(1024)] [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005D4 RID: 1492
		[LCIDConversion(1)]
		[DispId(760)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060005D5 RID: 1493
		// (set) Token: 0x060005D6 RID: 1494
		[DispId(792)]
		bool AutoFilterMode { [DispId(792)] [LCIDConversion(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(1024)] [DispId(792)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005D7 RID: 1495
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x060005D8 RID: 1496
		[LCIDConversion(1)]
		[DispId(557)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005D9 RID: 1497
		[DispId(279)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Calculate();

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060005DA RID: 1498
		// (set) Token: 0x060005DB RID: 1499
		[DispId(1424)]
		bool EnableCalculation { [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060005DC RID: 1500
		[DispId(238)]
		Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005DD RID: 1501
		[LCIDConversion(1)]
		[DispId(1060)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005DE RID: 1502
		[TypeLibFunc(64)]
		[DispId(824)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005DF RID: 1503
		[DispId(505)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060005E0 RID: 1504
		[DispId(1069)]
		Range CircularReference { [LCIDConversion(0)] [DispId(1069)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005E1 RID: 1505
		[LCIDConversion(0)]
		[DispId(970)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearArrows();

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060005E2 RID: 1506
		[DispId(241)]
		Range Columns { [TypeLibFunc(1024)] [DispId(241)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060005E3 RID: 1507
		[DispId(789)]
		XlConsolidationFunction ConsolidationFunction { [LCIDConversion(0)] [DispId(789)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060005E4 RID: 1508
		[DispId(790)]
		object ConsolidationOptions { [DispId(790)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060005E5 RID: 1509
		[DispId(791)]
		object ConsolidationSources { [LCIDConversion(0)] [DispId(791)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060005E6 RID: 1510
		// (set) Token: 0x060005E7 RID: 1511
		[DispId(643)]
		bool DisplayAutomaticPageBreaks { [TypeLibFunc(64)] [DispId(643)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(643)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005E8 RID: 1512
		[DispId(772)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005E9 RID: 1513
		[LCIDConversion(1)]
		[DispId(88)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005EA RID: 1514
		[DispId(836)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060005EB RID: 1515
		// (set) Token: 0x060005EC RID: 1516
		[DispId(1156)]
		bool EnableAutoFilter { [DispId(1156)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1156)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060005ED RID: 1517
		// (set) Token: 0x060005EE RID: 1518
		[DispId(1425)]
		XlEnableSelection EnableSelection { [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060005EF RID: 1519
		// (set) Token: 0x060005F0 RID: 1520
		[DispId(1157)]
		bool EnableOutlining { [LCIDConversion(0)] [DispId(1157)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1157)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060005F1 RID: 1521
		// (set) Token: 0x060005F2 RID: 1522
		[DispId(1158)]
		bool EnablePivotTable { [LCIDConversion(0)] [DispId(1158)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1158)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005F3 RID: 1523
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060005F4 RID: 1524
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060005F5 RID: 1525
		[DispId(800)]
		bool FilterMode { [DispId(800)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005F6 RID: 1526
		[DispId(1426)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetAllPageBreaks();

		// Token: 0x060005F7 RID: 1527
		[DispId(834)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005F8 RID: 1528
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(1113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005F9 RID: 1529
		[TypeLibFunc(64)]
		[DispId(841)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005FA RID: 1530
		[DispId(767)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005FB RID: 1531
		[DispId(832)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060005FC RID: 1532
		[DispId(442)]
		Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005FD RID: 1533
		[DispId(799)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060005FE RID: 1534
		// (set) Token: 0x060005FF RID: 1535
		[DispId(625)]
		string OnCalculate { [TypeLibFunc(64)] [DispId(625)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(625)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000600 RID: 1536
		// (set) Token: 0x06000601 RID: 1537
		[DispId(629)]
		string OnData { [DispId(629)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(629)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000602 RID: 1538
		// (set) Token: 0x06000603 RID: 1539
		[DispId(627)]
		string OnEntry { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(627)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(627)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000604 RID: 1540
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000605 RID: 1541
		[DispId(102)]
		Outline Outline { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000606 RID: 1542
		[LCIDConversion(1)]
		[DispId(801)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000607 RID: 1543
		[DispId(211)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x06000608 RID: 1544
		[LCIDConversion(6)]
		[DispId(1027)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel);

		// Token: 0x06000609 RID: 1545
		[LCIDConversion(1)]
		[DispId(771)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600060A RID: 1546
		[DispId(690)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PivotTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600060B RID: 1547
		[DispId(684)]
		[LCIDConversion(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600060C RID: 1548
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600060D RID: 1549
		[DispId(774)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600060E RID: 1550
		[DispId(258)]
		Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600060F RID: 1551
		[LCIDConversion(1)]
		[DispId(908)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Scenarios([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000610 RID: 1552
		// (set) Token: 0x06000611 RID: 1553
		[DispId(1433)]
		string ScrollArea { [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000612 RID: 1554
		[DispId(830)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000613 RID: 1555
		[LCIDConversion(0)]
		[DispId(794)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowAllData();

		// Token: 0x06000614 RID: 1556
		[DispId(409)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowDataForm();

		// Token: 0x06000615 RID: 1557
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(838)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000616 RID: 1558
		[DispId(407)]
		double StandardHeight { [DispId(407)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000617 RID: 1559
		// (set) Token: 0x06000618 RID: 1560
		[DispId(408)]
		double StandardWidth { [DispId(408)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000619 RID: 1561
		[TypeLibFunc(64)]
		[DispId(777)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600061A RID: 1562
		// (set) Token: 0x0600061B RID: 1563
		[DispId(402)]
		bool TransitionFormEntry { [DispId(402)] [LCIDConversion(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [LCIDConversion(0)] [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600061C RID: 1564
		[DispId(108)]
		XlSheetType Type { [DispId(108)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600061D RID: 1565
		[DispId(412)]
		Range UsedRange { [LCIDConversion(0)] [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600061E RID: 1566
		[DispId(1418)]
		HPageBreaks HPageBreaks { [DispId(1418)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600061F RID: 1567
		[DispId(1419)]
		VPageBreaks VPageBreaks { [DispId(1419)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000620 RID: 1568
		[DispId(1434)]
		QueryTables QueryTables { [DispId(1434)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000621 RID: 1569
		// (set) Token: 0x06000622 RID: 1570
		[DispId(1435)]
		bool DisplayPageBreaks { [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000623 RID: 1571
		[DispId(575)]
		Comments Comments { [DispId(575)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000624 RID: 1572
		[DispId(1393)]
		Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000625 RID: 1573
		[DispId(1436)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearCircles();

		// Token: 0x06000626 RID: 1574
		[DispId(1437)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CircleInvalid();

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000627 RID: 1575
		// (set) Token: 0x06000628 RID: 1576
		[DispId(648)]
		int _DisplayRightToLeft { [TypeLibFunc(1088)] [LCIDConversion(0)] [DispId(648)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(648)] [LCIDConversion(0)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000629 RID: 1577
		[DispId(793)]
		AutoFilter AutoFilter { [DispId(793)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600062A RID: 1578
		// (set) Token: 0x0600062B RID: 1579
		[DispId(1774)]
		bool DisplayRightToLeft { [DispId(1774)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1774)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600062C RID: 1580
		[DispId(1816)]
		Scripts Scripts { [DispId(1816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600062D RID: 1581
		[DispId(1772)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x0600062E RID: 1582
		[TypeLibFunc(1088)]
		[LCIDConversion(6)]
		[DispId(1817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreFinalYaa, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellScript);

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600062F RID: 1583
		[DispId(1041)]
		Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000630 RID: 1584
		[DispId(2021)]
		MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000631 RID: 1585
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000632 RID: 1586
		[DispId(2030)]
		CustomProperties CustomProperties { [DispId(2030)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000633 RID: 1587
		[DispId(2016)]
		SmartTags SmartTags { [DispId(2016)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000634 RID: 1588
		[DispId(176)]
		Protection Protection { [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000635 RID: 1589
		[LCIDConversion(7)]
		[DispId(1928)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NoHTMLFormatting);

		// Token: 0x06000636 RID: 1590
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowSorting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFiltering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowUsingPivotTables);

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000637 RID: 1591
		[DispId(2259)]
		ListObjects ListObjects { [DispId(2259)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000638 RID: 1592
		[DispId(2260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range XmlDataQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);

		// Token: 0x06000639 RID: 1593
		[DispId(2263)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range XmlMapQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);
	}
}
