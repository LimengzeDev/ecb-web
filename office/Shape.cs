using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000066 RID: 102
	[Guid("000C031C-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface Shape : _IMsoDispObj
	{
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600033A RID: 826
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600033B RID: 827
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600033C RID: 828
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600033D RID: 829
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x0600033E RID: 830
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600033F RID: 831
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x06000340 RID: 832
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06000341 RID: 833
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06000342 RID: 834
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06000343 RID: 835
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06000344 RID: 836
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06000345 RID: 837
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06000346 RID: 838
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom fScale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000347 RID: 839
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom fScale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000348 RID: 840
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06000349 RID: 841
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x0600034A RID: 842
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x0600034B RID: 843
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600034C RID: 844
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600034D RID: 845
		// (set) Token: 0x0600034E RID: 846
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600034F RID: 847
		// (set) Token: 0x06000350 RID: 848
		[DispId(102)]
		MsoBlackWhiteMode BlackWhiteMode { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000351 RID: 849
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000352 RID: 850
		[DispId(104)]
		int ConnectionSiteCount { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000353 RID: 851
		[DispId(105)]
		MsoTriState Connector { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000354 RID: 852
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000355 RID: 853
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000356 RID: 854
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000357 RID: 855
		// (set) Token: 0x06000358 RID: 856
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000359 RID: 857
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600035A RID: 858
		// (set) Token: 0x0600035B RID: 859
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600035C RID: 860
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600035D RID: 861
		// (set) Token: 0x0600035E RID: 862
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600035F RID: 863
		// (set) Token: 0x06000360 RID: 864
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000361 RID: 865
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000362 RID: 866
		// (set) Token: 0x06000363 RID: 867
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000364 RID: 868
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000365 RID: 869
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000366 RID: 870
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000367 RID: 871
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000368 RID: 872
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000369 RID: 873
		// (set) Token: 0x0600036A RID: 874
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600036B RID: 875
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600036C RID: 876
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600036D RID: 877
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600036E RID: 878
		// (set) Token: 0x0600036F RID: 879
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000370 RID: 880
		// (set) Token: 0x06000371 RID: 881
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000372 RID: 882
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000373 RID: 883
		[DispId(130)]
		Script Script { [DispId(130)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000374 RID: 884
		// (set) Token: 0x06000375 RID: 885
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000376 RID: 886
		[DispId(132)]
		MsoTriState HasDiagram { [DispId(132)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000377 RID: 887
		[DispId(133)]
		IMsoDiagram Diagram { [TypeLibFunc(64)] [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000378 RID: 888
		[DispId(134)]
		MsoTriState HasDiagramNode { [DispId(134)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000379 RID: 889
		[DispId(135)]
		DiagramNode DiagramNode { [DispId(135)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600037A RID: 890
		[DispId(136)]
		MsoTriState Child { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600037B RID: 891
		[DispId(137)]
		Shape ParentGroup { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600037C RID: 892
		[DispId(138)]
		CanvasShapes CanvasItems { [DispId(138)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600037D RID: 893
		[DispId(139)]
		int Id { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600037E RID: 894
		[TypeLibFunc(64)]
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x0600037F RID: 895
		[TypeLibFunc(64)]
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06000380 RID: 896
		[TypeLibFunc(64)]
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06000381 RID: 897
		[DispId(143)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x170001F8 RID: 504
		// (set) Token: 0x06000382 RID: 898
		[DispId(144)]
		string RTF { [DispId(144)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000383 RID: 899
		[DispId(145)]
		TextFrame2 TextFrame2 { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000384 RID: 900
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000385 RID: 901
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000386 RID: 902
		[DispId(148)]
		MsoTriState HasChart { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000387 RID: 903
		[DispId(149)]
		IMsoChart Chart { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000388 RID: 904
		// (set) Token: 0x06000389 RID: 905
		[DispId(150)]
		MsoShapeStyleIndex ShapeStyle { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600038A RID: 906
		// (set) Token: 0x0600038B RID: 907
		[DispId(151)]
		MsoBackgroundStyleIndex BackgroundStyle { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600038C RID: 908
		[DispId(152)]
		SoftEdgeFormat SoftEdge { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600038D RID: 909
		[DispId(153)]
		GlowFormat Glow { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600038E RID: 910
		[DispId(154)]
		ReflectionFormat Reflection { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600038F RID: 911
		[DispId(155)]
		MsoTriState HasSmartArt { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000390 RID: 912
		[DispId(156)]
		SmartArt SmartArt { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000391 RID: 913
		[DispId(157)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertTextToSmartArt([MarshalAs(UnmanagedType.Interface)] [In] SmartArtLayout Layout);

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000392 RID: 914
		// (set) Token: 0x06000393 RID: 915
		[DispId(158)]
		string Title { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
