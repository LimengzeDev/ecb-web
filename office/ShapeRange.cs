using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000067 RID: 103
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[Guid("000C031D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeRange : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000394 RID: 916
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000395 RID: 917
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000396 RID: 918
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000397 RID: 919
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000398 RID: 920
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000399 RID: 921
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600039A RID: 922
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Align([In] MsoAlignCmd AlignCmd, [In] MsoTriState RelativeTo);

		// Token: 0x0600039B RID: 923
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x0600039C RID: 924
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600039D RID: 925
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Distribute([In] MsoDistributeCmd DistributeCmd, [In] MsoTriState RelativeTo);

		// Token: 0x0600039E RID: 926
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Duplicate();

		// Token: 0x0600039F RID: 927
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x060003A0 RID: 928
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x060003A1 RID: 929
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x060003A2 RID: 930
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x060003A3 RID: 931
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Group();

		// Token: 0x060003A4 RID: 932
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x060003A5 RID: 933
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Regroup();

		// Token: 0x060003A6 RID: 934
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x060003A7 RID: 935
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom fScale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x060003A8 RID: 936
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom fScale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x060003A9 RID: 937
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060003AA RID: 938
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x060003AB RID: 939
		[DispId(27)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x060003AC RID: 940
		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060003AD RID: 941
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060003AE RID: 942
		// (set) Token: 0x060003AF RID: 943
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060003B0 RID: 944
		// (set) Token: 0x060003B1 RID: 945
		[DispId(102)]
		MsoBlackWhiteMode BlackWhiteMode { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060003B2 RID: 946
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060003B3 RID: 947
		[DispId(104)]
		int ConnectionSiteCount { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060003B4 RID: 948
		[DispId(105)]
		MsoTriState Connector { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060003B5 RID: 949
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060003B6 RID: 950
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060003B7 RID: 951
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060003B8 RID: 952
		// (set) Token: 0x060003B9 RID: 953
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060003BA RID: 954
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060003BB RID: 955
		// (set) Token: 0x060003BC RID: 956
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060003BD RID: 957
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060003BE RID: 958
		// (set) Token: 0x060003BF RID: 959
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060003C0 RID: 960
		// (set) Token: 0x060003C1 RID: 961
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060003C2 RID: 962
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060003C3 RID: 963
		// (set) Token: 0x060003C4 RID: 964
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060003C5 RID: 965
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060003C6 RID: 966
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060003C7 RID: 967
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060003C8 RID: 968
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060003C9 RID: 969
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060003CA RID: 970
		// (set) Token: 0x060003CB RID: 971
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060003CC RID: 972
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060003CD RID: 973
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060003CE RID: 974
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060003CF RID: 975
		// (set) Token: 0x060003D0 RID: 976
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060003D1 RID: 977
		// (set) Token: 0x060003D2 RID: 978
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060003D3 RID: 979
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060003D4 RID: 980
		[DispId(130)]
		Script Script { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060003D5 RID: 981
		// (set) Token: 0x060003D6 RID: 982
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060003D7 RID: 983
		[DispId(132)]
		MsoTriState HasDiagram { [TypeLibFunc(64)] [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060003D8 RID: 984
		[DispId(133)]
		IMsoDiagram Diagram { [TypeLibFunc(64)] [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060003D9 RID: 985
		[DispId(134)]
		MsoTriState HasDiagramNode { [DispId(134)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060003DA RID: 986
		[DispId(135)]
		DiagramNode DiagramNode { [DispId(135)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060003DB RID: 987
		[DispId(136)]
		MsoTriState Child { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060003DC RID: 988
		[DispId(137)]
		Shape ParentGroup { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060003DD RID: 989
		[DispId(138)]
		CanvasShapes CanvasItems { [DispId(138)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060003DE RID: 990
		[DispId(139)]
		int Id { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060003DF RID: 991
		[DispId(140)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x060003E0 RID: 992
		[DispId(141)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x060003E1 RID: 993
		[DispId(142)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x060003E2 RID: 994
		[TypeLibFunc(64)]
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x1700022F RID: 559
		// (set) Token: 0x060003E3 RID: 995
		[DispId(144)]
		string RTF { [TypeLibFunc(64)] [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060003E4 RID: 996
		[DispId(145)]
		TextFrame2 TextFrame2 { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060003E5 RID: 997
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x060003E6 RID: 998
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060003E7 RID: 999
		[DispId(148)]
		MsoTriState HasChart { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060003E8 RID: 1000
		[DispId(149)]
		IMsoChart Chart { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060003E9 RID: 1001
		// (set) Token: 0x060003EA RID: 1002
		[DispId(150)]
		MsoShapeStyleIndex ShapeStyle { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060003EB RID: 1003
		// (set) Token: 0x060003EC RID: 1004
		[DispId(151)]
		MsoBackgroundStyleIndex BackgroundStyle { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060003ED RID: 1005
		[DispId(152)]
		SoftEdgeFormat SoftEdge { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060003EE RID: 1006
		[DispId(153)]
		GlowFormat Glow { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060003EF RID: 1007
		[DispId(154)]
		ReflectionFormat Reflection { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060003F0 RID: 1008
		// (set) Token: 0x060003F1 RID: 1009
		[DispId(155)]
		string Title { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060003F2 RID: 1010
		[DispId(156)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MergeShapes([In] MsoMergeCmd MergeCmd, [MarshalAs(UnmanagedType.Interface)] [In] Shape PrimaryShape = null);
	}
}
