using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200019A RID: 410
	[Guid("000C1709-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoChart
	{
		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06000BDB RID: 3035
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06000BDD RID: 3037
		// (set) Token: 0x06000BDC RID: 3036
		[DispId(1610743809)]
		bool HasTitle { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06000BDE RID: 3038
		[DispId(1610743811)]
		IMsoChartTitle ChartTitle { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06000BDF RID: 3039
		// (set) Token: 0x06000BE0 RID: 3040
		[DispId(1610743812)]
		int DepthPercent { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06000BE1 RID: 3041
		// (set) Token: 0x06000BE2 RID: 3042
		[DispId(1610743814)]
		int Elevation { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06000BE3 RID: 3043
		// (set) Token: 0x06000BE4 RID: 3044
		[DispId(1610743816)]
		int GapDepth { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06000BE5 RID: 3045
		// (set) Token: 0x06000BE6 RID: 3046
		[DispId(1610743818)]
		int HeightPercent { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06000BE7 RID: 3047
		// (set) Token: 0x06000BE8 RID: 3048
		[DispId(1610743820)]
		int Perspective { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06000BE9 RID: 3049
		// (set) Token: 0x06000BEA RID: 3050
		[DispId(1610743822)]
		object RightAngleAxes { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06000BEB RID: 3051
		// (set) Token: 0x06000BEC RID: 3052
		[DispId(1610743824)]
		object Rotation { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06000BEE RID: 3054
		// (set) Token: 0x06000BED RID: 3053
		[DispId(1610743826)]
		XlDisplayBlanksAs DisplayBlanksAs { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000BF0 RID: 3056
		// (set) Token: 0x06000BEF RID: 3055
		[DispId(1610743828)]
		bool ProtectData { [DispId(1610743828)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1)] [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000BF2 RID: 3058
		// (set) Token: 0x06000BF1 RID: 3057
		[DispId(1610743830)]
		bool ProtectFormatting { [TypeLibFunc(1)] [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743830)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000BF4 RID: 3060
		// (set) Token: 0x06000BF3 RID: 3059
		[DispId(1610743832)]
		bool ProtectGoalSeek { [TypeLibFunc(1)] [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743832)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000BF6 RID: 3062
		// (set) Token: 0x06000BF5 RID: 3061
		[DispId(1610743834)]
		bool ProtectSelection { [DispId(1610743834)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1)] [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06000BF8 RID: 3064
		// (set) Token: 0x06000BF7 RID: 3063
		[DispId(1610743836)]
		bool ProtectChartObjects { [DispId(1610743836)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743836)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BF9 RID: 3065
		[TypeLibFunc(1)]
		[DispId(1610743838)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnProtect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06000BFA RID: 3066
		[TypeLibFunc(1)]
		[DispId(1610743839)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06000BFB RID: 3067
		[DispId(8)]
		object ChartGroups { [LCIDConversion(2)] [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000BFC RID: 3068
		[DispId(68)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000BFD RID: 3069
		[DispId(151)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IMsoLegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06000BFE RID: 3070
		// (set) Token: 0x06000BFF RID: 3071
		[DispId(109)]
		int SubType { [TypeLibFunc(64)] [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000C00 RID: 3072
		// (set) Token: 0x06000C01 RID: 3073
		[DispId(108)]
		int Type { [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000C02 RID: 3074
		[DispId(79)]
		IMsoCorners Corners { [TypeLibFunc(64)] [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C03 RID: 3075
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IMsoLegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000C04 RID: 3076
		// (set) Token: 0x06000C05 RID: 3077
		[DispId(1400)]
		XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000C06 RID: 3078
		// (set) Token: 0x06000C07 RID: 3079
		[DispId(1396)]
		bool HasDataTable { [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C08 RID: 3080
		[DispId(1401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TypeName);

		// Token: 0x06000C09 RID: 3081
		[DispId(1409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetChartElement([In] int x, [In] int y, [In] [Out] ref int ElementID, [In] [Out] ref int Arg1, [In] [Out] ref int Arg2);

		// Token: 0x06000C0A RID: 3082
		[DispId(1413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSourceData([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy);

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000C0B RID: 3083
		// (set) Token: 0x06000C0C RID: 3084
		[DispId(202)]
		XlRowCol PlotBy { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000C0D RID: 3085
		// (set) Token: 0x06000C0E RID: 3086
		[DispId(53)]
		bool HasLegend { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000C0F RID: 3087
		[DispId(84)]
		IMsoLegend Legend { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C10 RID: 3088
		[DispId(1610743861)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Axes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06000C12 RID: 3090
		// (set) Token: 0x06000C11 RID: 3089
		[DispId(1610743862)]
		object HasAxis { [DispId(1610743862)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743862)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06000C13 RID: 3091
		[DispId(1610743864)]
		IMsoWalls Walls { [DispId(1610743864)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000C14 RID: 3092
		[DispId(1610743865)]
		IMsoFloor Floor { [DispId(1610743865)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000C15 RID: 3093
		[DispId(1610743866)]
		IMsoPlotArea PlotArea { [DispId(1610743866)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000C16 RID: 3094
		// (set) Token: 0x06000C17 RID: 3095
		[DispId(92)]
		bool PlotVisibleOnly { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000C18 RID: 3096
		[DispId(1610743869)]
		IMsoChartArea ChartArea { [DispId(1610743869)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C19 RID: 3097
		[DispId(1610743870)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat([In] int rGallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varFormat);

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06000C1A RID: 3098
		// (set) Token: 0x06000C1B RID: 3099
		[DispId(1610743871)]
		bool AutoScaling { [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C1C RID: 3100
		[TypeLibFunc(1)]
		[DispId(1610743873)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string bstr);

		// Token: 0x06000C1D RID: 3101
		[LCIDConversion(11)]
		[DispId(1610743874)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChartWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varGallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varPlotBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varCategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varSeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varHasLegend, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varCategoryTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varValueTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varExtraTitle);

		// Token: 0x06000C1E RID: 3102
		[DispId(1610743875)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyPicture([In] int Appearance = 1, [In] int Format = -4147, [In] int Size = 2);

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000C1F RID: 3103
		[DispId(1610743876)]
		IMsoDataTable DataTable { [DispId(1610743876)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C20 RID: 3104
		[DispId(1610743877)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object varName, [In] int LocaleID, out int ObjType);

		// Token: 0x06000C21 RID: 3105
		[TypeLibFunc(1025)]
		[DispId(1610743878)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object varName, [In] int LocaleID);

		// Token: 0x06000C22 RID: 3106
		[DispId(1610743879)]
		[LCIDConversion(1)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varType);

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000C23 RID: 3107
		// (set) Token: 0x06000C24 RID: 3108
		[DispId(1610743880)]
		XlBarShape BarShape { [DispId(1610743880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C25 RID: 3109
		[DispId(1610743882)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Export([MarshalAs(UnmanagedType.BStr)] [In] string bstr, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varFilterName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varInteractive);

		// Token: 0x06000C26 RID: 3110
		[DispId(1610743883)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDefaultChart([MarshalAs(UnmanagedType.Struct)] [In] object varName);

		// Token: 0x06000C27 RID: 3111
		[DispId(1610743884)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string bstrFileName);

		// Token: 0x06000C28 RID: 3112
		[DispId(1610743885)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string bstrFileName);

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06000C29 RID: 3113
		[DispId(2377)]
		IMsoWalls SideWall { [DispId(2377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06000C2A RID: 3114
		[DispId(2378)]
		IMsoWalls BackWall { [DispId(2378)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06000C2B RID: 3115
		// (set) Token: 0x06000C2C RID: 3116
		[DispId(2465)]
		object ChartStyle { [DispId(2465)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2465)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000C2D RID: 3117
		[DispId(2466)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearToMatchStyle();

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000C2E RID: 3118
		[DispId(1814)]
		object PivotLayout { [DispId(1814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000C2F RID: 3119
		// (set) Token: 0x06000C30 RID: 3120
		[DispId(1815)]
		bool HasPivotFields { [TypeLibFunc(64)] [DispId(1815)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1815)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C31 RID: 3121
		[DispId(1610743894)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshPivotTable();

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000C33 RID: 3123
		// (set) Token: 0x06000C32 RID: 3122
		[DispId(1610743895)]
		bool ShowDataLabelsOverMaximum { [DispId(1610743895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C34 RID: 3124
		[DispId(2468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyLayout([In] int Layout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChartType);

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06000C35 RID: 3125
		[DispId(1610743898)]
		object Selection { [DispId(1610743898)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C36 RID: 3126
		[DispId(1610743899)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06000C37 RID: 3127
		[DispId(1610743900)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetElement([In] MsoChartElementType RHS);

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06000C38 RID: 3128
		[DispId(1610743901)]
		IMsoChartData ChartData { [DispId(1610743901)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06000C39 RID: 3129
		[DispId(1610743902)]
		IMsoChartFormat Format { [DispId(1610743902)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06000C3A RID: 3130
		[DispId(1610743903)]
		Shapes Shapes { [DispId(1610743903)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06000C3B RID: 3131
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000C3C RID: 3132
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000C3D RID: 3133
		[DispId(17)]
		IMsoChartGroup Area3DGroup { [DispId(17)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C3E RID: 3134
		[DispId(9)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AreaGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06000C3F RID: 3135
		[DispId(18)]
		IMsoChartGroup Bar3DGroup { [DispId(18)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C40 RID: 3136
		[TypeLibFunc(64)]
		[DispId(10)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object BarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06000C41 RID: 3137
		[DispId(19)]
		IMsoChartGroup Column3DGroup { [TypeLibFunc(64)] [DispId(19)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C42 RID: 3138
		[DispId(11)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ColumnGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06000C43 RID: 3139
		[DispId(20)]
		IMsoChartGroup Line3DGroup { [DispId(20)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C44 RID: 3140
		[DispId(12)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LineGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06000C45 RID: 3141
		[DispId(21)]
		IMsoChartGroup Pie3DGroup { [TypeLibFunc(64)] [DispId(21)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C46 RID: 3142
		[LCIDConversion(1)]
		[DispId(13)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PieGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000C47 RID: 3143
		[DispId(14)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DoughnutGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000C48 RID: 3144
		[DispId(15)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RadarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06000C49 RID: 3145
		[DispId(22)]
		IMsoChartGroup SurfaceGroup { [DispId(22)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C4A RID: 3146
		[LCIDConversion(1)]
		[DispId(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object XYGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000C4B RID: 3147
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06000C4C RID: 3148
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06000C4D RID: 3149
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06000C4E RID: 3150
		// (set) Token: 0x06000C4F RID: 3151
		[DispId(1610743923)]
		bool ShowReportFilterFieldButtons { [DispId(1610743923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06000C50 RID: 3152
		// (set) Token: 0x06000C51 RID: 3153
		[DispId(1610743925)]
		bool ShowLegendFieldButtons { [DispId(1610743925)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743925)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06000C52 RID: 3154
		// (set) Token: 0x06000C53 RID: 3155
		[DispId(1610743927)]
		bool ShowAxisFieldButtons { [DispId(1610743927)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743927)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06000C54 RID: 3156
		// (set) Token: 0x06000C55 RID: 3157
		[DispId(1610743929)]
		bool ShowValueFieldButtons { [DispId(1610743929)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743929)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06000C56 RID: 3158
		// (set) Token: 0x06000C57 RID: 3159
		[DispId(1610743931)]
		bool ShowAllFieldButtons { [DispId(1610743931)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743931)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A5 RID: 1701
		// (set) Token: 0x06000C58 RID: 3160
		[DispId(1610743933)]
		bool ProtectChartSheetFormatting { [DispId(1610743933)] [TypeLibFunc(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C59 RID: 3161
		[DispId(236)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object FullSeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06000C5B RID: 3163
		// (set) Token: 0x06000C5A RID: 3162
		[DispId(237)]
		XlCategoryLabelLevel CategoryLabelLevel { [DispId(237)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(237)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06000C5D RID: 3165
		// (set) Token: 0x06000C5C RID: 3164
		[DispId(238)]
		XlSeriesNameLevel SeriesNameLevel { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06000C5E RID: 3166
		[DispId(239)]
		bool HasHiddenContent { [DispId(239)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C5F RID: 3167
		[DispId(240)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteHiddenContent();

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06000C60 RID: 3168
		// (set) Token: 0x06000C61 RID: 3169
		[DispId(2467)]
		object ChartColor { [DispId(2467)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2467)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000C62 RID: 3170
		[DispId(2469)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearToMatchColorStyle();
	}
}
