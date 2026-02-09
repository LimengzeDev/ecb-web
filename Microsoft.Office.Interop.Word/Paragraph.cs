using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E0 RID: 224
	[TypeLibType(4288)]
	[Guid("00020957-0000-0000-C000-000000000046")]
	[DefaultMember("Range")]
	[ComImport]
	public interface Paragraph
	{
		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000567 RID: 1383
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000568 RID: 1384
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000569 RID: 1385
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600056A RID: 1386
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600056B RID: 1387
		// (set) Token: 0x0600056C RID: 1388
		[DispId(1102)]
		ParagraphFormat Format { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600056D RID: 1389
		// (set) Token: 0x0600056E RID: 1390
		[DispId(1103)]
		TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600056F RID: 1391
		// (set) Token: 0x06000570 RID: 1392
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000571 RID: 1393
		[DispId(13)]
		DropCap DropCap { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000572 RID: 1394
		// (set) Token: 0x06000573 RID: 1395
		[DispId(100)]
		object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000574 RID: 1396
		// (set) Token: 0x06000575 RID: 1397
		[DispId(101)]
		WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000576 RID: 1398
		// (set) Token: 0x06000577 RID: 1399
		[DispId(102)]
		int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000578 RID: 1400
		// (set) Token: 0x06000579 RID: 1401
		[DispId(103)]
		int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600057A RID: 1402
		// (set) Token: 0x0600057B RID: 1403
		[DispId(104)]
		int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600057C RID: 1404
		// (set) Token: 0x0600057D RID: 1405
		[DispId(105)]
		int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600057E RID: 1406
		// (set) Token: 0x0600057F RID: 1407
		[DispId(106)]
		float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000580 RID: 1408
		// (set) Token: 0x06000581 RID: 1409
		[DispId(107)]
		float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000582 RID: 1410
		// (set) Token: 0x06000583 RID: 1411
		[DispId(108)]
		float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000584 RID: 1412
		// (set) Token: 0x06000585 RID: 1413
		[DispId(109)]
		float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000586 RID: 1414
		// (set) Token: 0x06000587 RID: 1415
		[DispId(110)]
		WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000588 RID: 1416
		// (set) Token: 0x06000589 RID: 1417
		[DispId(111)]
		float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600058A RID: 1418
		// (set) Token: 0x0600058B RID: 1419
		[DispId(112)]
		float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600058C RID: 1420
		// (set) Token: 0x0600058D RID: 1421
		[DispId(113)]
		int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600058E RID: 1422
		// (set) Token: 0x0600058F RID: 1423
		[DispId(114)]
		int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000590 RID: 1424
		[DispId(116)]
		Shading Shading { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000591 RID: 1425
		// (set) Token: 0x06000592 RID: 1426
		[DispId(117)]
		int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000593 RID: 1427
		// (set) Token: 0x06000594 RID: 1428
		[DispId(118)]
		int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000595 RID: 1429
		// (set) Token: 0x06000596 RID: 1430
		[DispId(119)]
		int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000597 RID: 1431
		// (set) Token: 0x06000598 RID: 1432
		[DispId(120)]
		int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000599 RID: 1433
		// (set) Token: 0x0600059A RID: 1434
		[DispId(121)]
		int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x0600059B RID: 1435
		// (set) Token: 0x0600059C RID: 1436
		[DispId(122)]
		int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x0600059D RID: 1437
		// (set) Token: 0x0600059E RID: 1438
		[DispId(123)]
		WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600059F RID: 1439
		// (set) Token: 0x060005A0 RID: 1440
		[DispId(124)]
		int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060005A1 RID: 1441
		// (set) Token: 0x060005A2 RID: 1442
		[DispId(125)]
		int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060005A3 RID: 1443
		// (set) Token: 0x060005A4 RID: 1444
		[DispId(202)]
		WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005A5 RID: 1445
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CloseUp();

		// Token: 0x060005A6 RID: 1446
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenUp();

		// Token: 0x060005A7 RID: 1447
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOrCloseUp();

		// Token: 0x060005A8 RID: 1448
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabHangingIndent([In] short Count);

		// Token: 0x060005A9 RID: 1449
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabIndent([In] short Count);

		// Token: 0x060005AA RID: 1450
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x060005AB RID: 1451
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space1();

		// Token: 0x060005AC RID: 1452
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space15();

		// Token: 0x060005AD RID: 1453
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space2();

		// Token: 0x060005AE RID: 1454
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentCharWidth([In] short Count);

		// Token: 0x060005AF RID: 1455
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x060005B0 RID: 1456
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Paragraph Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x060005B1 RID: 1457
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Paragraph Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x060005B2 RID: 1458
		[DispId(326)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlinePromote();

		// Token: 0x060005B3 RID: 1459
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlineDemote();

		// Token: 0x060005B4 RID: 1460
		[DispId(328)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlineDemoteToBody();

		// Token: 0x060005B5 RID: 1461
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Indent();

		// Token: 0x060005B6 RID: 1462
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Outdent();

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060005B7 RID: 1463
		// (set) Token: 0x060005B8 RID: 1464
		[DispId(126)]
		float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060005B9 RID: 1465
		// (set) Token: 0x060005BA RID: 1466
		[DispId(127)]
		float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060005BB RID: 1467
		// (set) Token: 0x060005BC RID: 1468
		[DispId(128)]
		float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060005BD RID: 1469
		// (set) Token: 0x060005BE RID: 1470
		[DispId(129)]
		float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060005BF RID: 1471
		// (set) Token: 0x060005C0 RID: 1472
		[DispId(130)]
		float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060005C1 RID: 1473
		// (set) Token: 0x060005C2 RID: 1474
		[DispId(203)]
		WdReadingOrder ReadingOrder { [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060005C3 RID: 1475
		// (set) Token: 0x060005C4 RID: 1476
		[DispId(204)]
		string ID { [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060005C5 RID: 1477
		// (set) Token: 0x060005C6 RID: 1478
		[DispId(132)]
		int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060005C7 RID: 1479
		// (set) Token: 0x060005C8 RID: 1480
		[DispId(133)]
		int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060005C9 RID: 1481
		[DispId(134)]
		bool IsStyleSeparator { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005CA RID: 1482
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectNumber();
	}
}
