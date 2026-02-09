using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000269 RID: 617
	[Guid("00024439-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Shape
	{
		// Token: 0x17001A3F RID: 6719
		// (get) Token: 0x060034EE RID: 13550
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x060034EF RID: 13551
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x060034F0 RID: 13552
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060034F1 RID: 13553
		[DispId(1675)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x060034F2 RID: 13554
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060034F3 RID: 13555
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x060034F4 RID: 13556
		[DispId(1676)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x060034F5 RID: 13557
		[DispId(1678)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x060034F6 RID: 13558
		[DispId(1680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x060034F7 RID: 13559
		[DispId(1681)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x060034F8 RID: 13560
		[DispId(1682)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x060034F9 RID: 13561
		[DispId(1683)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x060034FA RID: 13562
		[DispId(1684)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x060034FB RID: 13563
		[DispId(1688)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x060034FC RID: 13564
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060034FD RID: 13565
		[DispId(1689)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x060034FE RID: 13566
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x060034FF RID: 13567
		[DispId(622)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17001A42 RID: 6722
		// (get) Token: 0x06003500 RID: 13568
		[DispId(1691)]
		Adjustments Adjustments { [DispId(1691)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A43 RID: 6723
		// (get) Token: 0x06003501 RID: 13569
		[DispId(1692)]
		TextFrame TextFrame { [DispId(1692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A44 RID: 6724
		// (get) Token: 0x06003502 RID: 13570
		// (set) Token: 0x06003503 RID: 13571
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A45 RID: 6725
		// (get) Token: 0x06003504 RID: 13572
		[DispId(1694)]
		CalloutFormat Callout { [DispId(1694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A46 RID: 6726
		// (get) Token: 0x06003505 RID: 13573
		[DispId(1695)]
		int ConnectionSiteCount { [DispId(1695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A47 RID: 6727
		// (get) Token: 0x06003506 RID: 13574
		[DispId(1696)]
		MsoTriState Connector { [DispId(1696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A48 RID: 6728
		// (get) Token: 0x06003507 RID: 13575
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [DispId(1697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A49 RID: 6729
		// (get) Token: 0x06003508 RID: 13576
		[DispId(1663)]
		FillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A4A RID: 6730
		// (get) Token: 0x06003509 RID: 13577
		[DispId(1698)]
		GroupShapes GroupItems { [DispId(1698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A4B RID: 6731
		// (get) Token: 0x0600350A RID: 13578
		// (set) Token: 0x0600350B RID: 13579
		[DispId(123)]
		float Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A4C RID: 6732
		// (get) Token: 0x0600350C RID: 13580
		[DispId(1699)]
		MsoTriState HorizontalFlip { [DispId(1699)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A4D RID: 6733
		// (get) Token: 0x0600350D RID: 13581
		// (set) Token: 0x0600350E RID: 13582
		[DispId(127)]
		float Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A4E RID: 6734
		// (get) Token: 0x0600350F RID: 13583
		[DispId(817)]
		LineFormat Line { [DispId(817)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A4F RID: 6735
		// (get) Token: 0x06003510 RID: 13584
		// (set) Token: 0x06003511 RID: 13585
		[DispId(1700)]
		MsoTriState LockAspectRatio { [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A50 RID: 6736
		// (get) Token: 0x06003512 RID: 13586
		// (set) Token: 0x06003513 RID: 13587
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A51 RID: 6737
		// (get) Token: 0x06003514 RID: 13588
		[DispId(1701)]
		ShapeNodes Nodes { [DispId(1701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A52 RID: 6738
		// (get) Token: 0x06003515 RID: 13589
		// (set) Token: 0x06003516 RID: 13590
		[DispId(59)]
		float Rotation { [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A53 RID: 6739
		// (get) Token: 0x06003517 RID: 13591
		[DispId(1631)]
		PictureFormat PictureFormat { [DispId(1631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A54 RID: 6740
		// (get) Token: 0x06003518 RID: 13592
		[DispId(103)]
		ShadowFormat Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A55 RID: 6741
		// (get) Token: 0x06003519 RID: 13593
		[DispId(1702)]
		TextEffectFormat TextEffect { [DispId(1702)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A56 RID: 6742
		// (get) Token: 0x0600351A RID: 13594
		[DispId(1703)]
		ThreeDFormat ThreeD { [DispId(1703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A57 RID: 6743
		// (get) Token: 0x0600351B RID: 13595
		// (set) Token: 0x0600351C RID: 13596
		[DispId(126)]
		float Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A58 RID: 6744
		// (get) Token: 0x0600351D RID: 13597
		[DispId(108)]
		MsoShapeType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A59 RID: 6745
		// (get) Token: 0x0600351E RID: 13598
		[DispId(1704)]
		MsoTriState VerticalFlip { [DispId(1704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A5A RID: 6746
		// (get) Token: 0x0600351F RID: 13599
		[DispId(621)]
		object Vertices { [DispId(621)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001A5B RID: 6747
		// (get) Token: 0x06003520 RID: 13600
		// (set) Token: 0x06003521 RID: 13601
		[DispId(558)]
		MsoTriState Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x06003522 RID: 13602
		// (set) Token: 0x06003523 RID: 13603
		[DispId(122)]
		float Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A5D RID: 6749
		// (get) Token: 0x06003524 RID: 13604
		[DispId(1705)]
		int ZOrderPosition { [DispId(1705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A5E RID: 6750
		// (get) Token: 0x06003525 RID: 13605
		[DispId(1706)]
		Hyperlink Hyperlink { [DispId(1706)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A5F RID: 6751
		// (get) Token: 0x06003526 RID: 13606
		// (set) Token: 0x06003527 RID: 13607
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A60 RID: 6752
		// (get) Token: 0x06003528 RID: 13608
		[DispId(1708)]
		object DrawingObject { [TypeLibFunc(64)] [DispId(1708)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A61 RID: 6753
		// (get) Token: 0x06003529 RID: 13609
		// (set) Token: 0x0600352A RID: 13610
		[DispId(596)]
		string OnAction { [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A62 RID: 6754
		// (get) Token: 0x0600352B RID: 13611
		// (set) Token: 0x0600352C RID: 13612
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A63 RID: 6755
		// (get) Token: 0x0600352D RID: 13613
		[DispId(620)]
		Range TopLeftCell { [DispId(620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A64 RID: 6756
		// (get) Token: 0x0600352E RID: 13614
		[DispId(615)]
		Range BottomRightCell { [DispId(615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A65 RID: 6757
		// (get) Token: 0x0600352F RID: 13615
		// (set) Token: 0x06003530 RID: 13616
		[DispId(617)]
		XlPlacement Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003531 RID: 13617
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06003532 RID: 13618
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06003533 RID: 13619
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CopyPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Appearance, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17001A66 RID: 6758
		// (get) Token: 0x06003534 RID: 13620
		[DispId(1709)]
		ControlFormat ControlFormat { [DispId(1709)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A67 RID: 6759
		// (get) Token: 0x06003535 RID: 13621
		[DispId(1710)]
		LinkFormat LinkFormat { [DispId(1710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A68 RID: 6760
		// (get) Token: 0x06003536 RID: 13622
		[DispId(1711)]
		OLEFormat OLEFormat { [DispId(1711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A69 RID: 6761
		// (get) Token: 0x06003537 RID: 13623
		[DispId(1712)]
		XlFormControl FormControlType { [DispId(1712)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A6A RID: 6762
		// (get) Token: 0x06003538 RID: 13624
		// (set) Token: 0x06003539 RID: 13625
		[DispId(1891)]
		string AlternativeText { [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A6B RID: 6763
		// (get) Token: 0x0600353A RID: 13626
		[DispId(1892)]
		Script Script { [DispId(1892)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A6C RID: 6764
		// (get) Token: 0x0600353B RID: 13627
		[DispId(2165)]
		DiagramNode DiagramNode { [DispId(2165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x0600353C RID: 13628
		[DispId(2166)]
		MsoTriState HasDiagramNode { [DispId(2166)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x0600353D RID: 13629
		[DispId(2167)]
		Diagram Diagram { [DispId(2167)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x0600353E RID: 13630
		[DispId(2168)]
		MsoTriState HasDiagram { [DispId(2168)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x0600353F RID: 13631
		[DispId(2169)]
		MsoTriState Child { [DispId(2169)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A71 RID: 6769
		// (get) Token: 0x06003540 RID: 13632
		[DispId(2170)]
		Shape ParentGroup { [DispId(2170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x06003541 RID: 13633
		[DispId(2171)]
		CanvasShapes CanvasItems { [TypeLibFunc(64)] [DispId(2171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x06003542 RID: 13634
		[DispId(570)]
		int ID { [DispId(570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003543 RID: 13635
		[TypeLibFunc(64)]
		[DispId(2172)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06003544 RID: 13636
		[DispId(2173)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06003545 RID: 13637
		[TypeLibFunc(64)]
		[DispId(2174)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06003546 RID: 13638
		[TypeLibFunc(64)]
		[DispId(2175)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);
	}
}
