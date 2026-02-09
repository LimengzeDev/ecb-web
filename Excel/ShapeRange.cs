using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200026B RID: 619
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002443B-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ShapeRange
	{
		// Token: 0x17001A79 RID: 6777
		// (get) Token: 0x0600355F RID: 13663
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A7A RID: 6778
		// (get) Token: 0x06003560 RID: 13664
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A7B RID: 6779
		// (get) Token: 0x06003561 RID: 13665
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A7C RID: 6780
		// (get) Token: 0x06003562 RID: 13666
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003563 RID: 13667
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06003564 RID: 13668
		[DispId(0)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06003565 RID: 13669
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06003566 RID: 13670
		[DispId(1740)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Align([In] MsoAlignCmd AlignCmd, [In] MsoTriState RelativeTo);

		// Token: 0x06003567 RID: 13671
		[DispId(1675)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06003568 RID: 13672
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003569 RID: 13673
		[DispId(1742)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Distribute([In] MsoDistributeCmd DistributeCmd, [In] MsoTriState RelativeTo);

		// Token: 0x0600356A RID: 13674
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Duplicate();

		// Token: 0x0600356B RID: 13675
		[DispId(1676)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x0600356C RID: 13676
		[DispId(1678)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x0600356D RID: 13677
		[DispId(1680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x0600356E RID: 13678
		[DispId(1681)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x0600356F RID: 13679
		[DispId(46)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Group();

		// Token: 0x06003570 RID: 13680
		[DispId(1682)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06003571 RID: 13681
		[DispId(1683)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06003572 RID: 13682
		[DispId(1744)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Regroup();

		// Token: 0x06003573 RID: 13683
		[DispId(1684)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06003574 RID: 13684
		[DispId(1688)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06003575 RID: 13685
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003576 RID: 13686
		[DispId(1689)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06003577 RID: 13687
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06003578 RID: 13688
		[DispId(622)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17001A7D RID: 6781
		// (get) Token: 0x06003579 RID: 13689
		[DispId(1691)]
		Adjustments Adjustments { [DispId(1691)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A7E RID: 6782
		// (get) Token: 0x0600357A RID: 13690
		[DispId(1692)]
		TextFrame TextFrame { [DispId(1692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A7F RID: 6783
		// (get) Token: 0x0600357B RID: 13691
		// (set) Token: 0x0600357C RID: 13692
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A80 RID: 6784
		// (get) Token: 0x0600357D RID: 13693
		[DispId(1694)]
		CalloutFormat Callout { [DispId(1694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A81 RID: 6785
		// (get) Token: 0x0600357E RID: 13694
		[DispId(1695)]
		int ConnectionSiteCount { [DispId(1695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A82 RID: 6786
		// (get) Token: 0x0600357F RID: 13695
		[DispId(1696)]
		MsoTriState Connector { [DispId(1696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A83 RID: 6787
		// (get) Token: 0x06003580 RID: 13696
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [DispId(1697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A84 RID: 6788
		// (get) Token: 0x06003581 RID: 13697
		[DispId(1663)]
		FillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A85 RID: 6789
		// (get) Token: 0x06003582 RID: 13698
		[DispId(1698)]
		GroupShapes GroupItems { [DispId(1698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A86 RID: 6790
		// (get) Token: 0x06003583 RID: 13699
		// (set) Token: 0x06003584 RID: 13700
		[DispId(123)]
		float Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A87 RID: 6791
		// (get) Token: 0x06003585 RID: 13701
		[DispId(1699)]
		MsoTriState HorizontalFlip { [DispId(1699)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A88 RID: 6792
		// (get) Token: 0x06003586 RID: 13702
		// (set) Token: 0x06003587 RID: 13703
		[DispId(127)]
		float Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A89 RID: 6793
		// (get) Token: 0x06003588 RID: 13704
		[DispId(817)]
		LineFormat Line { [DispId(817)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A8A RID: 6794
		// (get) Token: 0x06003589 RID: 13705
		// (set) Token: 0x0600358A RID: 13706
		[DispId(1700)]
		MsoTriState LockAspectRatio { [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A8B RID: 6795
		// (get) Token: 0x0600358B RID: 13707
		// (set) Token: 0x0600358C RID: 13708
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A8C RID: 6796
		// (get) Token: 0x0600358D RID: 13709
		[DispId(1701)]
		ShapeNodes Nodes { [DispId(1701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A8D RID: 6797
		// (get) Token: 0x0600358E RID: 13710
		// (set) Token: 0x0600358F RID: 13711
		[DispId(59)]
		float Rotation { [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A8E RID: 6798
		// (get) Token: 0x06003590 RID: 13712
		[DispId(1631)]
		PictureFormat PictureFormat { [DispId(1631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A8F RID: 6799
		// (get) Token: 0x06003591 RID: 13713
		[DispId(103)]
		ShadowFormat Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A90 RID: 6800
		// (get) Token: 0x06003592 RID: 13714
		[DispId(1702)]
		TextEffectFormat TextEffect { [DispId(1702)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A91 RID: 6801
		// (get) Token: 0x06003593 RID: 13715
		[DispId(1703)]
		ThreeDFormat ThreeD { [DispId(1703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A92 RID: 6802
		// (get) Token: 0x06003594 RID: 13716
		// (set) Token: 0x06003595 RID: 13717
		[DispId(126)]
		float Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A93 RID: 6803
		// (get) Token: 0x06003596 RID: 13718
		[DispId(108)]
		MsoShapeType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A94 RID: 6804
		// (get) Token: 0x06003597 RID: 13719
		[DispId(1704)]
		MsoTriState VerticalFlip { [DispId(1704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A95 RID: 6805
		// (get) Token: 0x06003598 RID: 13720
		[DispId(621)]
		object Vertices { [DispId(621)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001A96 RID: 6806
		// (get) Token: 0x06003599 RID: 13721
		// (set) Token: 0x0600359A RID: 13722
		[DispId(558)]
		MsoTriState Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A97 RID: 6807
		// (get) Token: 0x0600359B RID: 13723
		// (set) Token: 0x0600359C RID: 13724
		[DispId(122)]
		float Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x0600359D RID: 13725
		[DispId(1705)]
		int ZOrderPosition { [DispId(1705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x0600359E RID: 13726
		// (set) Token: 0x0600359F RID: 13727
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A9A RID: 6810
		// (get) Token: 0x060035A0 RID: 13728
		// (set) Token: 0x060035A1 RID: 13729
		[DispId(1891)]
		string AlternativeText { [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A9B RID: 6811
		// (get) Token: 0x060035A2 RID: 13730
		[DispId(2165)]
		DiagramNode DiagramNode { [DispId(2165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A9C RID: 6812
		// (get) Token: 0x060035A3 RID: 13731
		[DispId(2166)]
		MsoTriState HasDiagramNode { [DispId(2166)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A9D RID: 6813
		// (get) Token: 0x060035A4 RID: 13732
		[DispId(2167)]
		Diagram Diagram { [DispId(2167)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A9E RID: 6814
		// (get) Token: 0x060035A5 RID: 13733
		[DispId(2168)]
		MsoTriState HasDiagram { [DispId(2168)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A9F RID: 6815
		// (get) Token: 0x060035A6 RID: 13734
		[DispId(2169)]
		MsoTriState Child { [DispId(2169)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AA0 RID: 6816
		// (get) Token: 0x060035A7 RID: 13735
		[DispId(2170)]
		Shape ParentGroup { [DispId(2170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AA1 RID: 6817
		// (get) Token: 0x060035A8 RID: 13736
		[DispId(2171)]
		CanvasShapes CanvasItems { [DispId(2171)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AA2 RID: 6818
		// (get) Token: 0x060035A9 RID: 13737
		[DispId(570)]
		int ID { [DispId(570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060035AA RID: 13738
		[DispId(2172)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x060035AB RID: 13739
		[DispId(2173)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x060035AC RID: 13740
		[DispId(2174)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x060035AD RID: 13741
		[TypeLibFunc(64)]
		[DispId(2175)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);
	}
}
