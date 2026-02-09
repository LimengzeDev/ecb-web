using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B8 RID: 440
	[Guid("000C1713-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoAxis
	{
		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06000F09 RID: 3849
		// (set) Token: 0x06000F0A RID: 3850
		[DispId(1610743808)]
		bool AxisBetweenCategories { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06000F0B RID: 3851
		[DispId(1610743810)]
		XlAxisGroup AxisGroup { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06000F0C RID: 3852
		[DispId(1610743811)]
		IMsoAxisTitle AxisTitle { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06000F0D RID: 3853
		// (set) Token: 0x06000F0E RID: 3854
		[DispId(1610743812)]
		object CategoryNames { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06000F0F RID: 3855
		// (set) Token: 0x06000F10 RID: 3856
		[DispId(1610743814)]
		XlAxisCrosses Crosses { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06000F11 RID: 3857
		// (set) Token: 0x06000F12 RID: 3858
		[DispId(1610743816)]
		double CrossesAt { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000F13 RID: 3859
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06000F14 RID: 3860
		// (set) Token: 0x06000F15 RID: 3861
		[DispId(1610743819)]
		bool HasMajorGridlines { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06000F16 RID: 3862
		// (set) Token: 0x06000F17 RID: 3863
		[DispId(1610743821)]
		bool HasMinorGridlines { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06000F18 RID: 3864
		// (set) Token: 0x06000F19 RID: 3865
		[DispId(1610743823)]
		bool HasTitle { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06000F1A RID: 3866
		[DispId(1610743825)]
		GridLines MajorGridlines { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06000F1B RID: 3867
		// (set) Token: 0x06000F1C RID: 3868
		[DispId(1610743826)]
		XlTickMark MajorTickMark { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06000F1D RID: 3869
		// (set) Token: 0x06000F1E RID: 3870
		[DispId(1610743828)]
		double MajorUnit { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06000F1F RID: 3871
		// (set) Token: 0x06000F20 RID: 3872
		[DispId(1610743830)]
		double LogBase { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06000F21 RID: 3873
		// (set) Token: 0x06000F22 RID: 3874
		[DispId(1610743832)]
		bool TickLabelSpacingIsAuto { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06000F23 RID: 3875
		// (set) Token: 0x06000F24 RID: 3876
		[DispId(1610743834)]
		bool MajorUnitIsAuto { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06000F25 RID: 3877
		// (set) Token: 0x06000F26 RID: 3878
		[DispId(1610743836)]
		double MaximumScale { [DispId(1610743836)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743836)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06000F27 RID: 3879
		// (set) Token: 0x06000F28 RID: 3880
		[DispId(1610743838)]
		bool MaximumScaleIsAuto { [DispId(1610743838)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743838)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06000F29 RID: 3881
		// (set) Token: 0x06000F2A RID: 3882
		[DispId(1610743840)]
		double MinimumScale { [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06000F2B RID: 3883
		// (set) Token: 0x06000F2C RID: 3884
		[DispId(1610743842)]
		bool MinimumScaleIsAuto { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06000F2D RID: 3885
		[DispId(1610743844)]
		GridLines MinorGridlines { [DispId(1610743844)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06000F2E RID: 3886
		// (set) Token: 0x06000F2F RID: 3887
		[DispId(1610743845)]
		XlTickMark MinorTickMark { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06000F30 RID: 3888
		// (set) Token: 0x06000F31 RID: 3889
		[DispId(1610743847)]
		double MinorUnit { [DispId(1610743847)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743847)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06000F32 RID: 3890
		// (set) Token: 0x06000F33 RID: 3891
		[DispId(1610743849)]
		bool MinorUnitIsAuto { [DispId(1610743849)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743849)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06000F34 RID: 3892
		// (set) Token: 0x06000F35 RID: 3893
		[DispId(1610743851)]
		bool ReversePlotOrder { [DispId(1610743851)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743851)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06000F36 RID: 3894
		// (set) Token: 0x06000F37 RID: 3895
		[DispId(1610743853)]
		XlScaleType ScaleType { [DispId(1610743853)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743853)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000F38 RID: 3896
		[DispId(1610743855)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06000F39 RID: 3897
		// (set) Token: 0x06000F3A RID: 3898
		[DispId(1610743856)]
		XlTickLabelPosition TickLabelPosition { [DispId(1610743856)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743856)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06000F3B RID: 3899
		[DispId(1610743858)]
		IMsoTickLabels TickLabels { [DispId(1610743858)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06000F3C RID: 3900
		// (set) Token: 0x06000F3D RID: 3901
		[DispId(1610743859)]
		int TickLabelSpacing { [DispId(1610743859)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743859)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06000F3E RID: 3902
		// (set) Token: 0x06000F3F RID: 3903
		[DispId(1610743861)]
		int TickMarkSpacing { [DispId(1610743861)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743861)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06000F40 RID: 3904
		// (set) Token: 0x06000F41 RID: 3905
		[DispId(1610743863)]
		XlAxisType Type { [DispId(1610743863)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743863)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06000F42 RID: 3906
		// (set) Token: 0x06000F43 RID: 3907
		[DispId(1610743865)]
		XlTimeUnit BaseUnit { [DispId(1610743865)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743865)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06000F44 RID: 3908
		// (set) Token: 0x06000F45 RID: 3909
		[DispId(1610743867)]
		bool BaseUnitIsAuto { [DispId(1610743867)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743867)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06000F46 RID: 3910
		// (set) Token: 0x06000F47 RID: 3911
		[DispId(1610743869)]
		XlTimeUnit MajorUnitScale { [DispId(1610743869)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743869)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06000F48 RID: 3912
		// (set) Token: 0x06000F49 RID: 3913
		[DispId(1610743871)]
		XlTimeUnit MinorUnitScale { [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06000F4A RID: 3914
		// (set) Token: 0x06000F4B RID: 3915
		[DispId(1610743873)]
		XlCategoryType CategoryType { [DispId(1610743873)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743873)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06000F4C RID: 3916
		[DispId(1610743875)]
		double Left { [DispId(1610743875)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06000F4D RID: 3917
		[DispId(1610743876)]
		double Top { [DispId(1610743876)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06000F4E RID: 3918
		[DispId(1610743877)]
		double Width { [DispId(1610743877)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06000F4F RID: 3919
		[DispId(1610743878)]
		double Height { [DispId(1610743878)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06000F50 RID: 3920
		// (set) Token: 0x06000F51 RID: 3921
		[DispId(1610743879)]
		XlDisplayUnit DisplayUnit { [DispId(1610743879)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743879)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06000F52 RID: 3922
		// (set) Token: 0x06000F53 RID: 3923
		[DispId(1610743881)]
		double DisplayUnitCustom { [DispId(1610743881)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743881)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06000F54 RID: 3924
		// (set) Token: 0x06000F55 RID: 3925
		[DispId(1610743883)]
		bool HasDisplayUnitLabel { [DispId(1610743883)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06000F56 RID: 3926
		[DispId(1610743885)]
		IMsoDisplayUnitLabel DisplayUnitLabel { [DispId(1610743885)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06000F57 RID: 3927
		[DispId(1610743886)]
		IMsoBorder Border { [DispId(1610743886)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06000F58 RID: 3928
		[DispId(1610743887)]
		string Name { [DispId(1610743887)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06000F59 RID: 3929
		[DispId(1610743888)]
		IMsoChartFormat Format { [DispId(1610743888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06000F5A RID: 3930
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06000F5B RID: 3931
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06000F5C RID: 3932
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
