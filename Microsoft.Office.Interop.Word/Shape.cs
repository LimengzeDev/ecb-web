using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000157 RID: 343
	[TypeLibType(4288)]
	[Guid("000209A0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Shape
	{
		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06000EE7 RID: 3815
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06000EE8 RID: 3816
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06000EE9 RID: 3817
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06000EEA RID: 3818
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06000EEB RID: 3819
		// (set) Token: 0x06000EEC RID: 3820
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06000EED RID: 3821
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06000EEE RID: 3822
		[DispId(104)]
		int ConnectionSiteCount { [TypeLibFunc(64)] [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06000EEF RID: 3823
		[DispId(105)]
		MsoTriState Connector { [DispId(105)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06000EF0 RID: 3824
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [DispId(106)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06000EF1 RID: 3825
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06000EF2 RID: 3826
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06000EF3 RID: 3827
		// (set) Token: 0x06000EF4 RID: 3828
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06000EF5 RID: 3829
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06000EF6 RID: 3830
		// (set) Token: 0x06000EF7 RID: 3831
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06000EF8 RID: 3832
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06000EF9 RID: 3833
		// (set) Token: 0x06000EFA RID: 3834
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06000EFB RID: 3835
		// (set) Token: 0x06000EFC RID: 3836
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06000EFD RID: 3837
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06000EFE RID: 3838
		// (set) Token: 0x06000EFF RID: 3839
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06000F00 RID: 3840
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06000F01 RID: 3841
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06000F02 RID: 3842
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06000F03 RID: 3843
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06000F04 RID: 3844
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06000F05 RID: 3845
		// (set) Token: 0x06000F06 RID: 3846
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06000F07 RID: 3847
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06000F08 RID: 3848
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06000F09 RID: 3849
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06000F0A RID: 3850
		// (set) Token: 0x06000F0B RID: 3851
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06000F0C RID: 3852
		// (set) Token: 0x06000F0D RID: 3853
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06000F0E RID: 3854
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06000F0F RID: 3855
		[DispId(1001)]
		Hyperlink Hyperlink { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06000F10 RID: 3856
		// (set) Token: 0x06000F11 RID: 3857
		[DispId(300)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06000F12 RID: 3858
		// (set) Token: 0x06000F13 RID: 3859
		[DispId(301)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06000F14 RID: 3860
		// (set) Token: 0x06000F15 RID: 3861
		[DispId(302)]
		int LockAnchor { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06000F16 RID: 3862
		[DispId(303)]
		WrapFormat WrapFormat { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06000F17 RID: 3863
		[DispId(500)]
		OLEFormat OLEFormat { [DispId(500)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06000F18 RID: 3864
		[DispId(501)]
		Range Anchor { [DispId(501)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06000F19 RID: 3865
		[DispId(502)]
		LinkFormat LinkFormat { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000F1A RID: 3866
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06000F1B RID: 3867
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000F1C RID: 3868
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x06000F1D RID: 3869
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06000F1E RID: 3870
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06000F1F RID: 3871
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06000F20 RID: 3872
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06000F21 RID: 3873
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06000F22 RID: 3874
		[TypeLibFunc(64)]
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06000F23 RID: 3875
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000F24 RID: 3876
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000F25 RID: 3877
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x06000F26 RID: 3878
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06000F27 RID: 3879
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06000F28 RID: 3880
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x06000F29 RID: 3881
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape ConvertToInlineShape();

		// Token: 0x06000F2A RID: 3882
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frame ConvertToFrame();

		// Token: 0x06000F2B RID: 3883
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06000F2C RID: 3884
		// (set) Token: 0x06000F2D RID: 3885
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06000F2E RID: 3886
		[DispId(503)]
		Script Script { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06000F2F RID: 3887
		[DispId(132)]
		MsoTriState HasDiagram { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06000F30 RID: 3888
		[DispId(133)]
		IMsoDiagram Diagram { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06000F31 RID: 3889
		[DispId(134)]
		MsoTriState HasDiagramNode { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06000F32 RID: 3890
		[DispId(135)]
		DiagramNode DiagramNode { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06000F33 RID: 3891
		[DispId(136)]
		MsoTriState Child { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06000F34 RID: 3892
		[DispId(137)]
		Shape ParentGroup { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06000F35 RID: 3893
		[DispId(138)]
		CanvasShapes CanvasItems { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06000F36 RID: 3894
		[DispId(139)]
		int ID { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F37 RID: 3895
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06000F38 RID: 3896
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06000F39 RID: 3897
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06000F3A RID: 3898
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x17000854 RID: 2132
		// (set) Token: 0x06000F3B RID: 3899
		[DispId(144)]
		string RTF { [DispId(144)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06000F3C RID: 3900
		// (set) Token: 0x06000F3D RID: 3901
		[DispId(145)]
		int LayoutInCell { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
