using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200015E RID: 350
	[Guid("00020848-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAxis
	{
		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060017D6 RID: 6102
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060017D7 RID: 6103
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060017D8 RID: 6104
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060017D9 RID: 6105
		// (set) Token: 0x060017DA RID: 6106
		[DispId(45)]
		bool AxisBetweenCategories { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060017DB RID: 6107
		[DispId(47)]
		XlAxisGroup AxisGroup { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060017DC RID: 6108
		[DispId(82)]
		AxisTitle AxisTitle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060017DD RID: 6109
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060017DE RID: 6110
		// (set) Token: 0x060017DF RID: 6111
		[DispId(156)]
		object CategoryNames { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060017E0 RID: 6112
		// (set) Token: 0x060017E1 RID: 6113
		[DispId(42)]
		XlAxisCrosses Crosses { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060017E2 RID: 6114
		// (set) Token: 0x060017E3 RID: 6115
		[DispId(43)]
		double CrossesAt { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060017E4 RID: 6116
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060017E5 RID: 6117
		// (set) Token: 0x060017E6 RID: 6118
		[DispId(24)]
		bool HasMajorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060017E7 RID: 6119
		// (set) Token: 0x060017E8 RID: 6120
		[DispId(25)]
		bool HasMinorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060017E9 RID: 6121
		// (set) Token: 0x060017EA RID: 6122
		[DispId(54)]
		bool HasTitle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060017EB RID: 6123
		[DispId(89)]
		Gridlines MajorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060017EC RID: 6124
		// (set) Token: 0x060017ED RID: 6125
		[DispId(26)]
		XlTickMark MajorTickMark { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060017EE RID: 6126
		// (set) Token: 0x060017EF RID: 6127
		[DispId(37)]
		double MajorUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060017F0 RID: 6128
		// (set) Token: 0x060017F1 RID: 6129
		[DispId(38)]
		bool MajorUnitIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060017F2 RID: 6130
		// (set) Token: 0x060017F3 RID: 6131
		[DispId(35)]
		double MaximumScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060017F4 RID: 6132
		// (set) Token: 0x060017F5 RID: 6133
		[DispId(36)]
		bool MaximumScaleIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060017F6 RID: 6134
		// (set) Token: 0x060017F7 RID: 6135
		[DispId(33)]
		double MinimumScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060017F8 RID: 6136
		// (set) Token: 0x060017F9 RID: 6137
		[DispId(34)]
		bool MinimumScaleIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060017FA RID: 6138
		[DispId(90)]
		Gridlines MinorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060017FB RID: 6139
		// (set) Token: 0x060017FC RID: 6140
		[DispId(27)]
		XlTickMark MinorTickMark { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060017FD RID: 6141
		// (set) Token: 0x060017FE RID: 6142
		[DispId(39)]
		double MinorUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060017FF RID: 6143
		// (set) Token: 0x06001800 RID: 6144
		[DispId(40)]
		bool MinorUnitIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06001801 RID: 6145
		// (set) Token: 0x06001802 RID: 6146
		[DispId(44)]
		bool ReversePlotOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06001803 RID: 6147
		// (set) Token: 0x06001804 RID: 6148
		[DispId(41)]
		XlScaleType ScaleType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001805 RID: 6149
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06001806 RID: 6150
		// (set) Token: 0x06001807 RID: 6151
		[DispId(28)]
		XlTickLabelPosition TickLabelPosition { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06001808 RID: 6152
		[DispId(91)]
		TickLabels TickLabels { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06001809 RID: 6153
		// (set) Token: 0x0600180A RID: 6154
		[DispId(29)]
		int TickLabelSpacing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x0600180B RID: 6155
		// (set) Token: 0x0600180C RID: 6156
		[DispId(31)]
		int TickMarkSpacing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x0600180D RID: 6157
		// (set) Token: 0x0600180E RID: 6158
		[DispId(108)]
		XlAxisType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x0600180F RID: 6159
		// (set) Token: 0x06001810 RID: 6160
		[DispId(1647)]
		XlTimeUnit BaseUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06001811 RID: 6161
		// (set) Token: 0x06001812 RID: 6162
		[DispId(1648)]
		bool BaseUnitIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06001813 RID: 6163
		// (set) Token: 0x06001814 RID: 6164
		[DispId(1649)]
		XlTimeUnit MajorUnitScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06001815 RID: 6165
		// (set) Token: 0x06001816 RID: 6166
		[DispId(1650)]
		XlTimeUnit MinorUnitScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06001817 RID: 6167
		// (set) Token: 0x06001818 RID: 6168
		[DispId(1651)]
		XlCategoryType CategoryType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06001819 RID: 6169
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x0600181A RID: 6170
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x0600181B RID: 6171
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600181C RID: 6172
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x0600181D RID: 6173
		// (set) Token: 0x0600181E RID: 6174
		[DispId(1886)]
		XlDisplayUnit DisplayUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x0600181F RID: 6175
		// (set) Token: 0x06001820 RID: 6176
		[DispId(1887)]
		double DisplayUnitCustom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06001821 RID: 6177
		// (set) Token: 0x06001822 RID: 6178
		[DispId(1888)]
		bool HasDisplayUnitLabel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06001823 RID: 6179
		[DispId(1889)]
		DisplayUnitLabel DisplayUnitLabel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
