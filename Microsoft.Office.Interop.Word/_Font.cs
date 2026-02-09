using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E5 RID: 229
	[TypeLibType(4304)]
	[Guid("00020952-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Font
	{
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000645 RID: 1605
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000646 RID: 1606
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000647 RID: 1607
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000648 RID: 1608
		[DispId(10)]
		Font Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000649 RID: 1609
		// (set) Token: 0x0600064A RID: 1610
		[DispId(130)]
		int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600064B RID: 1611
		// (set) Token: 0x0600064C RID: 1612
		[DispId(131)]
		int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600064D RID: 1613
		// (set) Token: 0x0600064E RID: 1614
		[DispId(132)]
		int Hidden { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x0600064F RID: 1615
		// (set) Token: 0x06000650 RID: 1616
		[DispId(133)]
		int SmallCaps { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000651 RID: 1617
		// (set) Token: 0x06000652 RID: 1618
		[DispId(134)]
		int AllCaps { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000653 RID: 1619
		// (set) Token: 0x06000654 RID: 1620
		[DispId(135)]
		int StrikeThrough { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000655 RID: 1621
		// (set) Token: 0x06000656 RID: 1622
		[DispId(136)]
		int DoubleStrikeThrough { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000657 RID: 1623
		// (set) Token: 0x06000658 RID: 1624
		[DispId(137)]
		WdColorIndex ColorIndex { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000659 RID: 1625
		// (set) Token: 0x0600065A RID: 1626
		[DispId(138)]
		int Subscript { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600065B RID: 1627
		// (set) Token: 0x0600065C RID: 1628
		[DispId(139)]
		int Superscript { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600065D RID: 1629
		// (set) Token: 0x0600065E RID: 1630
		[DispId(140)]
		WdUnderline Underline { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x0600065F RID: 1631
		// (set) Token: 0x06000660 RID: 1632
		[DispId(141)]
		float Size { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000661 RID: 1633
		// (set) Token: 0x06000662 RID: 1634
		[DispId(142)]
		string Name { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000663 RID: 1635
		// (set) Token: 0x06000664 RID: 1636
		[DispId(143)]
		int Position { [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000665 RID: 1637
		// (set) Token: 0x06000666 RID: 1638
		[DispId(144)]
		float Spacing { [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000667 RID: 1639
		// (set) Token: 0x06000668 RID: 1640
		[DispId(145)]
		int Scaling { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000669 RID: 1641
		// (set) Token: 0x0600066A RID: 1642
		[DispId(146)]
		int Shadow { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600066B RID: 1643
		// (set) Token: 0x0600066C RID: 1644
		[DispId(147)]
		int Outline { [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x0600066D RID: 1645
		// (set) Token: 0x0600066E RID: 1646
		[DispId(148)]
		int Emboss { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600066F RID: 1647
		// (set) Token: 0x06000670 RID: 1648
		[DispId(149)]
		float Kerning { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000671 RID: 1649
		// (set) Token: 0x06000672 RID: 1650
		[DispId(150)]
		int Engrave { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000673 RID: 1651
		// (set) Token: 0x06000674 RID: 1652
		[DispId(151)]
		WdAnimation Animation { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000675 RID: 1653
		// (set) Token: 0x06000676 RID: 1654
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000677 RID: 1655
		[DispId(153)]
		Shading Shading { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000678 RID: 1656
		// (set) Token: 0x06000679 RID: 1657
		[DispId(154)]
		WdEmphasisMark EmphasisMark { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600067A RID: 1658
		// (set) Token: 0x0600067B RID: 1659
		[DispId(155)]
		bool DisableCharacterSpaceGrid { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x0600067C RID: 1660
		// (set) Token: 0x0600067D RID: 1661
		[DispId(156)]
		string NameFarEast { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x0600067E RID: 1662
		// (set) Token: 0x0600067F RID: 1663
		[DispId(157)]
		string NameAscii { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000680 RID: 1664
		// (set) Token: 0x06000681 RID: 1665
		[DispId(158)]
		string NameOther { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000682 RID: 1666
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grow();

		// Token: 0x06000683 RID: 1667
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink();

		// Token: 0x06000684 RID: 1668
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000685 RID: 1669
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAsTemplateDefault();

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000686 RID: 1670
		// (set) Token: 0x06000687 RID: 1671
		[DispId(159)]
		WdColor Color { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000688 RID: 1672
		// (set) Token: 0x06000689 RID: 1673
		[DispId(160)]
		int BoldBi { [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600068A RID: 1674
		// (set) Token: 0x0600068B RID: 1675
		[DispId(161)]
		int ItalicBi { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600068C RID: 1676
		// (set) Token: 0x0600068D RID: 1677
		[DispId(162)]
		float SizeBi { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600068E RID: 1678
		// (set) Token: 0x0600068F RID: 1679
		[DispId(163)]
		string NameBi { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000690 RID: 1680
		// (set) Token: 0x06000691 RID: 1681
		[DispId(164)]
		WdColorIndex ColorIndexBi { [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000692 RID: 1682
		// (set) Token: 0x06000693 RID: 1683
		[DispId(165)]
		WdColor DiacriticColor { [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000694 RID: 1684
		// (set) Token: 0x06000695 RID: 1685
		[DispId(166)]
		WdColor UnderlineColor { [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
