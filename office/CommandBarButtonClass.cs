using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using stdole;

namespace Microsoft.Office.Core
{
	// Token: 0x02000099 RID: 153
	[Guid("55F88891-7708-11D1-ACEB-006008961DA5")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Core._CommandBarButtonEvents\0\0")]
	[ComImport]
	public class CommandBarButtonClass : _CommandBarButton, CommandBarButton, _CommandBarButtonEvents_Event
	{
		// Token: 0x0600061B RID: 1563
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CommandBarButtonClass();

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600061C RID: 1564
		[DispId(-5000)]
		public virtual extern object accParent { [TypeLibFunc(1088)] [DispId(-5000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600061D RID: 1565
		[DispId(-5001)]
		public virtual extern int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x0600061E RID: 1566
		[DispId(-5002)]
		public virtual extern object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600061F RID: 1567
		// (set) Token: 0x0600062F RID: 1583
		[DispId(-5003)]
		public virtual extern string accName { [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000620 RID: 1568
		// (set) Token: 0x06000630 RID: 1584
		[DispId(-5004)]
		public virtual extern string accValue { [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000621 RID: 1569
		[DispId(-5005)]
		public virtual extern string accDescription { [DispId(-5005)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000622 RID: 1570
		[DispId(-5006)]
		public virtual extern object accRole { [TypeLibFunc(1088)] [DispId(-5006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000623 RID: 1571
		[DispId(-5007)]
		public virtual extern object accState { [DispId(-5007)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000624 RID: 1572
		[DispId(-5008)]
		public virtual extern string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000625 RID: 1573
		[DispId(-5009)]
		public virtual extern int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000626 RID: 1574
		[DispId(-5010)]
		public virtual extern string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000627 RID: 1575
		[DispId(-5011)]
		public virtual extern object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000628 RID: 1576
		[DispId(-5012)]
		public virtual extern object accSelection { [TypeLibFunc(1088)] [DispId(-5012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000629 RID: 1577
		[DispId(-5013)]
		public virtual extern string accDefaultAction { [TypeLibFunc(1088)] [DispId(-5013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600062A RID: 1578
		[DispId(-5014)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x0600062B RID: 1579
		[DispId(-5015)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x0600062C RID: 1580
		[TypeLibFunc(1088)]
		[DispId(-5016)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x0600062D RID: 1581
		[TypeLibFunc(1088)]
		[DispId(-5017)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x0600062E RID: 1582
		[TypeLibFunc(1088)]
		[DispId(-5018)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000631 RID: 1585
		[DispId(1610809344)]
		public virtual extern object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000632 RID: 1586
		[DispId(1610809345)]
		public virtual extern int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000633 RID: 1587
		// (set) Token: 0x06000634 RID: 1588
		[DispId(1610874880)]
		public virtual extern bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000635 RID: 1589
		[DispId(1610874882)]
		public virtual extern bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000636 RID: 1590
		// (set) Token: 0x06000637 RID: 1591
		[DispId(1610874883)]
		public virtual extern string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000638 RID: 1592
		[DispId(1610874885)]
		public virtual extern object Control { [TypeLibFunc(64)] [DispId(1610874885)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000639 RID: 1593
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x0600063A RID: 1594
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600063B RID: 1595
		// (set) Token: 0x0600063C RID: 1596
		[DispId(1610874888)]
		public virtual extern string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600063D RID: 1597
		// (set) Token: 0x0600063E RID: 1598
		[DispId(1610874890)]
		public virtual extern bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600063F RID: 1599
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Execute();

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000640 RID: 1600
		// (set) Token: 0x06000641 RID: 1601
		[DispId(1610874893)]
		public virtual extern int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000642 RID: 1602
		// (set) Token: 0x06000643 RID: 1603
		[DispId(1610874895)]
		public virtual extern int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000644 RID: 1604
		// (set) Token: 0x06000645 RID: 1605
		[DispId(1610874897)]
		public virtual extern string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000646 RID: 1606
		[DispId(1610874899)]
		public virtual extern int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000647 RID: 1607
		[DispId(1610874900)]
		public virtual extern int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000648 RID: 1608
		[DispId(1610874901)]
		public virtual extern int InstanceId { [DispId(1610874901)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000649 RID: 1609
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600064A RID: 1610
		[DispId(1610874903)]
		public virtual extern int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x0600064B RID: 1611
		// (set) Token: 0x0600064C RID: 1612
		[DispId(1610874904)]
		public virtual extern MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x0600064D RID: 1613
		// (set) Token: 0x0600064E RID: 1614
		[DispId(1610874906)]
		public virtual extern string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x0600064F RID: 1615
		[DispId(1610874908)]
		public virtual extern CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000650 RID: 1616
		// (set) Token: 0x06000651 RID: 1617
		[DispId(1610874909)]
		public virtual extern string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000652 RID: 1618
		// (set) Token: 0x06000653 RID: 1619
		[DispId(1610874911)]
		public virtual extern int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000654 RID: 1620
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x06000655 RID: 1621
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFocus();

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000656 RID: 1622
		// (set) Token: 0x06000657 RID: 1623
		[DispId(1610874915)]
		public virtual extern string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000658 RID: 1624
		// (set) Token: 0x06000659 RID: 1625
		[DispId(1610874917)]
		public virtual extern string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600065A RID: 1626
		[DispId(1610874919)]
		public virtual extern int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x0600065B RID: 1627
		[DispId(1610874920)]
		public virtual extern MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600065C RID: 1628
		// (set) Token: 0x0600065D RID: 1629
		[DispId(1610874921)]
		public virtual extern bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600065E RID: 1630
		// (set) Token: 0x0600065F RID: 1631
		[DispId(1610874923)]
		public virtual extern int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000660 RID: 1632
		[DispId(1610874925)]
		public virtual extern bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000661 RID: 1633
		[DispId(1610874926)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved1();

		// Token: 0x06000662 RID: 1634
		[DispId(1610874927)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved2();

		// Token: 0x06000663 RID: 1635
		[DispId(1610874928)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved3();

		// Token: 0x06000664 RID: 1636
		[DispId(1610874929)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved4();

		// Token: 0x06000665 RID: 1637
		[DispId(1610874930)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved5();

		// Token: 0x06000666 RID: 1638
		[TypeLibFunc(64)]
		[DispId(1610874931)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved6();

		// Token: 0x06000667 RID: 1639
		[TypeLibFunc(64)]
		[DispId(1610874932)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved7();

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000668 RID: 1640
		// (set) Token: 0x06000669 RID: 1641
		[DispId(1610940416)]
		public virtual extern bool BuiltInFace { [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600066A RID: 1642
		[DispId(1610940418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyFace();

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600066B RID: 1643
		// (set) Token: 0x0600066C RID: 1644
		[DispId(1610940419)]
		public virtual extern int FaceId { [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600066D RID: 1645
		[DispId(1610940421)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PasteFace();

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600066E RID: 1646
		// (set) Token: 0x0600066F RID: 1647
		[DispId(1610940422)]
		public virtual extern string ShortcutText { [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000670 RID: 1648
		// (set) Token: 0x06000671 RID: 1649
		[DispId(1610940424)]
		public virtual extern MsoButtonState State { [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000672 RID: 1650
		// (set) Token: 0x06000673 RID: 1651
		[DispId(1610940426)]
		public virtual extern MsoButtonStyle Style { [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000674 RID: 1652
		// (set) Token: 0x06000675 RID: 1653
		[DispId(1610940428)]
		public virtual extern MsoCommandBarButtonHyperlinkType HyperlinkType { [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000676 RID: 1654
		// (set) Token: 0x06000677 RID: 1655
		[ComAliasName("stdole.IPictureDisp")]
		[DispId(1610940430)]
		public virtual extern IPictureDisp Picture { [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.IPictureDisp")] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.IPictureDisp")] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000678 RID: 1656
		// (set) Token: 0x06000679 RID: 1657
		[DispId(1610940432)]
		[ComAliasName("stdole.IPictureDisp")]
		public virtual extern IPictureDisp Mask { [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.IPictureDisp")] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.IPictureDisp")] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x0600067A RID: 1658
		[DispId(1610940434)]
		public virtual extern object InstanceIdPtr { [TypeLibFunc(64)] [DispId(1610940434)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600067B RID: 1659
		// (remove) Token: 0x0600067C RID: 1660
		public virtual extern event _CommandBarButtonEvents_ClickEventHandler Click;
	}
}
