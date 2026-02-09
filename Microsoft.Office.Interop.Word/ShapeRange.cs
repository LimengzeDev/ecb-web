using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000155 RID: 341
	[Guid("000209B5-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ShapeRange : IEnumerable
	{
		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06000E85 RID: 3717
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06000E86 RID: 3718
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06000E87 RID: 3719
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06000E88 RID: 3720
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E89 RID: 3721
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06000E8A RID: 3722
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06000E8B RID: 3723
		// (set) Token: 0x06000E8C RID: 3724
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06000E8D RID: 3725
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06000E8E RID: 3726
		[DispId(104)]
		int ConnectionSiteCount { [DispId(104)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06000E8F RID: 3727
		[DispId(105)]
		MsoTriState Connector { [TypeLibFunc(64)] [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06000E90 RID: 3728
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [DispId(106)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06000E91 RID: 3729
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06000E92 RID: 3730
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06000E93 RID: 3731
		// (set) Token: 0x06000E94 RID: 3732
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06000E95 RID: 3733
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06000E96 RID: 3734
		// (set) Token: 0x06000E97 RID: 3735
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06000E98 RID: 3736
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06000E99 RID: 3737
		// (set) Token: 0x06000E9A RID: 3738
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06000E9B RID: 3739
		// (set) Token: 0x06000E9C RID: 3740
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06000E9D RID: 3741
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06000E9E RID: 3742
		// (set) Token: 0x06000E9F RID: 3743
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06000EA0 RID: 3744
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06000EA1 RID: 3745
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06000EA2 RID: 3746
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06000EA3 RID: 3747
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06000EA4 RID: 3748
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06000EA5 RID: 3749
		// (set) Token: 0x06000EA6 RID: 3750
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06000EA7 RID: 3751
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06000EA8 RID: 3752
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06000EA9 RID: 3753
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06000EAA RID: 3754
		// (set) Token: 0x06000EAB RID: 3755
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06000EAC RID: 3756
		// (set) Token: 0x06000EAD RID: 3757
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06000EAE RID: 3758
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06000EAF RID: 3759
		[DispId(1001)]
		Hyperlink Hyperlink { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06000EB0 RID: 3760
		// (set) Token: 0x06000EB1 RID: 3761
		[DispId(300)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06000EB2 RID: 3762
		// (set) Token: 0x06000EB3 RID: 3763
		[DispId(301)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06000EB4 RID: 3764
		// (set) Token: 0x06000EB5 RID: 3765
		[DispId(302)]
		int LockAnchor { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06000EB6 RID: 3766
		[DispId(303)]
		WrapFormat WrapFormat { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06000EB7 RID: 3767
		[DispId(304)]
		Range Anchor { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000812 RID: 2066
		[DispId(0)]
		Shape this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000EB9 RID: 3769
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Align([In] MsoAlignCmd Align, [In] int RelativeTo);

		// Token: 0x06000EBA RID: 3770
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06000EBB RID: 3771
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000EBC RID: 3772
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Distribute([In] MsoDistributeCmd Distribute, [In] int RelativeTo);

		// Token: 0x06000EBD RID: 3773
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Duplicate();

		// Token: 0x06000EBE RID: 3774
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06000EBF RID: 3775
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06000EC0 RID: 3776
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06000EC1 RID: 3777
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06000EC2 RID: 3778
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Group();

		// Token: 0x06000EC3 RID: 3779
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06000EC4 RID: 3780
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Regroup();

		// Token: 0x06000EC5 RID: 3781
		[TypeLibFunc(64)]
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06000EC6 RID: 3782
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000EC7 RID: 3783
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000EC8 RID: 3784
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x06000EC9 RID: 3785
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06000ECA RID: 3786
		[DispId(27)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06000ECB RID: 3787
		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x06000ECC RID: 3788
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frame ConvertToFrame();

		// Token: 0x06000ECD RID: 3789
		[DispId(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape ConvertToInlineShape();

		// Token: 0x06000ECE RID: 3790
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06000ECF RID: 3791
		// (set) Token: 0x06000ED0 RID: 3792
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06000ED1 RID: 3793
		[DispId(132)]
		MsoTriState HasDiagram { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06000ED2 RID: 3794
		[DispId(133)]
		IMsoDiagram Diagram { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06000ED3 RID: 3795
		[DispId(134)]
		MsoTriState HasDiagramNode { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06000ED4 RID: 3796
		[DispId(135)]
		DiagramNode DiagramNode { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06000ED5 RID: 3797
		[DispId(136)]
		MsoTriState Child { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06000ED6 RID: 3798
		[DispId(137)]
		Shape ParentGroup { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06000ED7 RID: 3799
		[DispId(138)]
		CanvasShapes CanvasItems { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06000ED8 RID: 3800
		[DispId(139)]
		int ID { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000ED9 RID: 3801
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06000EDA RID: 3802
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06000EDB RID: 3803
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06000EDC RID: 3804
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x1700081C RID: 2076
		// (set) Token: 0x06000EDD RID: 3805
		[DispId(144)]
		string RTF { [DispId(144)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06000EDE RID: 3806
		// (set) Token: 0x06000EDF RID: 3807
		[DispId(145)]
		int LayoutInCell { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
