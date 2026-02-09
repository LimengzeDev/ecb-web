using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E4 RID: 228
	[TypeLibType(4304)]
	[Guid("00020953-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _ParagraphFormat
	{
		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060005EF RID: 1519
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060005F0 RID: 1520
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060005F1 RID: 1521
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060005F2 RID: 1522
		[DispId(10)]
		ParagraphFormat Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060005F3 RID: 1523
		// (set) Token: 0x060005F4 RID: 1524
		[DispId(100)]
		object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060005F5 RID: 1525
		// (set) Token: 0x060005F6 RID: 1526
		[DispId(101)]
		WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060005F7 RID: 1527
		// (set) Token: 0x060005F8 RID: 1528
		[DispId(102)]
		int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060005F9 RID: 1529
		// (set) Token: 0x060005FA RID: 1530
		[DispId(103)]
		int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060005FB RID: 1531
		// (set) Token: 0x060005FC RID: 1532
		[DispId(104)]
		int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060005FD RID: 1533
		// (set) Token: 0x060005FE RID: 1534
		[DispId(105)]
		int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060005FF RID: 1535
		// (set) Token: 0x06000600 RID: 1536
		[DispId(106)]
		float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000601 RID: 1537
		// (set) Token: 0x06000602 RID: 1538
		[DispId(107)]
		float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000603 RID: 1539
		// (set) Token: 0x06000604 RID: 1540
		[DispId(108)]
		float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000605 RID: 1541
		// (set) Token: 0x06000606 RID: 1542
		[DispId(109)]
		float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000607 RID: 1543
		// (set) Token: 0x06000608 RID: 1544
		[DispId(110)]
		WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000609 RID: 1545
		// (set) Token: 0x0600060A RID: 1546
		[DispId(111)]
		float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600060B RID: 1547
		// (set) Token: 0x0600060C RID: 1548
		[DispId(112)]
		float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600060D RID: 1549
		// (set) Token: 0x0600060E RID: 1550
		[DispId(113)]
		int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600060F RID: 1551
		// (set) Token: 0x06000610 RID: 1552
		[DispId(114)]
		int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000611 RID: 1553
		// (set) Token: 0x06000612 RID: 1554
		[DispId(117)]
		int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000613 RID: 1555
		// (set) Token: 0x06000614 RID: 1556
		[DispId(118)]
		int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000615 RID: 1557
		// (set) Token: 0x06000616 RID: 1558
		[DispId(119)]
		int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000617 RID: 1559
		// (set) Token: 0x06000618 RID: 1560
		[DispId(120)]
		int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000619 RID: 1561
		// (set) Token: 0x0600061A RID: 1562
		[DispId(121)]
		int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600061B RID: 1563
		// (set) Token: 0x0600061C RID: 1564
		[DispId(122)]
		int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x0600061D RID: 1565
		// (set) Token: 0x0600061E RID: 1566
		[DispId(123)]
		WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x0600061F RID: 1567
		// (set) Token: 0x06000620 RID: 1568
		[DispId(124)]
		int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000621 RID: 1569
		// (set) Token: 0x06000622 RID: 1570
		[DispId(125)]
		int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000623 RID: 1571
		// (set) Token: 0x06000624 RID: 1572
		[DispId(1103)]
		TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000625 RID: 1573
		// (set) Token: 0x06000626 RID: 1574
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000627 RID: 1575
		[DispId(1101)]
		Shading Shading { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000628 RID: 1576
		// (set) Token: 0x06000629 RID: 1577
		[DispId(202)]
		WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600062A RID: 1578
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CloseUp();

		// Token: 0x0600062B RID: 1579
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenUp();

		// Token: 0x0600062C RID: 1580
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOrCloseUp();

		// Token: 0x0600062D RID: 1581
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabHangingIndent([In] short Count);

		// Token: 0x0600062E RID: 1582
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabIndent([In] short Count);

		// Token: 0x0600062F RID: 1583
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000630 RID: 1584
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space1();

		// Token: 0x06000631 RID: 1585
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space15();

		// Token: 0x06000632 RID: 1586
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space2();

		// Token: 0x06000633 RID: 1587
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentCharWidth([In] short Count);

		// Token: 0x06000634 RID: 1588
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000635 RID: 1589
		// (set) Token: 0x06000636 RID: 1590
		[DispId(126)]
		float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000637 RID: 1591
		// (set) Token: 0x06000638 RID: 1592
		[DispId(127)]
		float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000639 RID: 1593
		// (set) Token: 0x0600063A RID: 1594
		[DispId(128)]
		float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x0600063B RID: 1595
		// (set) Token: 0x0600063C RID: 1596
		[DispId(129)]
		float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600063D RID: 1597
		// (set) Token: 0x0600063E RID: 1598
		[DispId(130)]
		float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600063F RID: 1599
		// (set) Token: 0x06000640 RID: 1600
		[DispId(131)]
		WdReadingOrder ReadingOrder { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000641 RID: 1601
		// (set) Token: 0x06000642 RID: 1602
		[DispId(132)]
		int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000643 RID: 1603
		// (set) Token: 0x06000644 RID: 1604
		[DispId(133)]
		int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
