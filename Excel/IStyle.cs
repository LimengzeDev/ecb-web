using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E7 RID: 231
	[Guid("00020852-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IStyle
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600063A RID: 1594
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600063B RID: 1595
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600063C RID: 1596
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600063D RID: 1597
		// (set) Token: 0x0600063E RID: 1598
		[DispId(1063)]
		bool AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600063F RID: 1599
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000640 RID: 1600
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000641 RID: 1601
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000642 RID: 1602
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000643 RID: 1603
		// (set) Token: 0x06000644 RID: 1604
		[DispId(262)]
		bool FormulaHidden { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000645 RID: 1605
		// (set) Token: 0x06000646 RID: 1606
		[DispId(136)]
		XlHAlign HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000647 RID: 1607
		// (set) Token: 0x06000648 RID: 1608
		[DispId(413)]
		bool IncludeAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000649 RID: 1609
		// (set) Token: 0x0600064A RID: 1610
		[DispId(414)]
		bool IncludeBorder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600064B RID: 1611
		// (set) Token: 0x0600064C RID: 1612
		[DispId(415)]
		bool IncludeFont { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600064D RID: 1613
		// (set) Token: 0x0600064E RID: 1614
		[DispId(416)]
		bool IncludeNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600064F RID: 1615
		// (set) Token: 0x06000650 RID: 1616
		[DispId(417)]
		bool IncludePatterns { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000651 RID: 1617
		// (set) Token: 0x06000652 RID: 1618
		[DispId(418)]
		bool IncludeProtection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000653 RID: 1619
		// (set) Token: 0x06000654 RID: 1620
		[DispId(201)]
		int IndentLevel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000655 RID: 1621
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000656 RID: 1622
		// (set) Token: 0x06000657 RID: 1623
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000658 RID: 1624
		// (set) Token: 0x06000659 RID: 1625
		[DispId(208)]
		object MergeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600065A RID: 1626
		[DispId(110)]
		string Name { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600065B RID: 1627
		[DispId(937)]
		string NameLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600065C RID: 1628
		// (set) Token: 0x0600065D RID: 1629
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600065E RID: 1630
		// (set) Token: 0x0600065F RID: 1631
		[DispId(1097)]
		string NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000660 RID: 1632
		// (set) Token: 0x06000661 RID: 1633
		[DispId(134)]
		XlOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000662 RID: 1634
		// (set) Token: 0x06000663 RID: 1635
		[DispId(209)]
		bool ShrinkToFit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000664 RID: 1636
		[DispId(6)]
		string Value { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000665 RID: 1637
		// (set) Token: 0x06000666 RID: 1638
		[DispId(137)]
		XlVAlign VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000667 RID: 1639
		// (set) Token: 0x06000668 RID: 1640
		[DispId(276)]
		bool WrapText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000669 RID: 1641
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600066A RID: 1642
		// (set) Token: 0x0600066B RID: 1643
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
