using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006B RID: 107
	[Guid("000C0321-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ThreeDFormat : _IMsoDispObj
	{
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000438 RID: 1080
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000439 RID: 1081
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x0600043A RID: 1082
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600043B RID: 1083
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationX([In] float Increment);

		// Token: 0x0600043C RID: 1084
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationY([In] float Increment);

		// Token: 0x0600043D RID: 1085
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetRotation();

		// Token: 0x0600043E RID: 1086
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetThreeDFormat([In] MsoPresetThreeDFormat PresetThreeDFormat);

		// Token: 0x0600043F RID: 1087
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetExtrusionDirection([In] MsoPresetExtrusionDirection PresetExtrusionDirection);

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000440 RID: 1088
		// (set) Token: 0x06000441 RID: 1089
		[DispId(100)]
		float Depth { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000442 RID: 1090
		[DispId(101)]
		ColorFormat ExtrusionColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000443 RID: 1091
		// (set) Token: 0x06000444 RID: 1092
		[DispId(102)]
		MsoExtrusionColorType ExtrusionColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000445 RID: 1093
		// (set) Token: 0x06000446 RID: 1094
		[DispId(103)]
		MsoTriState Perspective { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000447 RID: 1095
		[DispId(104)]
		MsoPresetExtrusionDirection PresetExtrusionDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000448 RID: 1096
		// (set) Token: 0x06000449 RID: 1097
		[DispId(105)]
		MsoPresetLightingDirection PresetLightingDirection { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600044A RID: 1098
		// (set) Token: 0x0600044B RID: 1099
		[DispId(106)]
		MsoPresetLightingSoftness PresetLightingSoftness { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600044C RID: 1100
		// (set) Token: 0x0600044D RID: 1101
		[DispId(107)]
		MsoPresetMaterial PresetMaterial { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600044E RID: 1102
		[DispId(108)]
		MsoPresetThreeDFormat PresetThreeDFormat { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600044F RID: 1103
		// (set) Token: 0x06000450 RID: 1104
		[DispId(109)]
		float RotationX { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000451 RID: 1105
		// (set) Token: 0x06000452 RID: 1106
		[DispId(110)]
		float RotationY { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000453 RID: 1107
		// (set) Token: 0x06000454 RID: 1108
		[DispId(111)]
		MsoTriState Visible { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000455 RID: 1109
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPresetCamera([In] MsoPresetCamera PresetCamera);

		// Token: 0x06000456 RID: 1110
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationZ([In] float Increment);

		// Token: 0x06000457 RID: 1111
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationHorizontal([In] float Increment);

		// Token: 0x06000458 RID: 1112
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationVertical([In] float Increment);

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000459 RID: 1113
		// (set) Token: 0x0600045A RID: 1114
		[DispId(112)]
		MsoLightRigType PresetLighting { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600045B RID: 1115
		// (set) Token: 0x0600045C RID: 1116
		[DispId(113)]
		float Z { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600045D RID: 1117
		// (set) Token: 0x0600045E RID: 1118
		[DispId(114)]
		MsoBevelType BevelTopType { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600045F RID: 1119
		// (set) Token: 0x06000460 RID: 1120
		[DispId(115)]
		float BevelTopInset { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000461 RID: 1121
		// (set) Token: 0x06000462 RID: 1122
		[DispId(116)]
		float BevelTopDepth { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000463 RID: 1123
		// (set) Token: 0x06000464 RID: 1124
		[DispId(117)]
		MsoBevelType BevelBottomType { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000465 RID: 1125
		// (set) Token: 0x06000466 RID: 1126
		[DispId(118)]
		float BevelBottomInset { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000467 RID: 1127
		// (set) Token: 0x06000468 RID: 1128
		[DispId(119)]
		float BevelBottomDepth { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000469 RID: 1129
		[DispId(120)]
		MsoPresetCamera PresetCamera { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600046A RID: 1130
		// (set) Token: 0x0600046B RID: 1131
		[DispId(121)]
		float RotationZ { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600046C RID: 1132
		// (set) Token: 0x0600046D RID: 1133
		[DispId(122)]
		float ContourWidth { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600046E RID: 1134
		[DispId(123)]
		ColorFormat ContourColor { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600046F RID: 1135
		// (set) Token: 0x06000470 RID: 1136
		[DispId(124)]
		float FieldOfView { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000471 RID: 1137
		// (set) Token: 0x06000472 RID: 1138
		[DispId(125)]
		MsoTriState ProjectText { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000473 RID: 1139
		// (set) Token: 0x06000474 RID: 1140
		[DispId(126)]
		float LightAngle { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
