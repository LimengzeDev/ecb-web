using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001AF RID: 431
	[Guid("000C170B-0000-0000-C000-000000000046")]
	[TypeLibType(4368)]
	[ComImport]
	public interface IMsoSeries
	{
		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06000DAA RID: 3498
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000DAB RID: 3499
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IMsoLegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06000DAC RID: 3500
		// (set) Token: 0x06000DAD RID: 3501
		[DispId(47)]
		XlAxisGroup AxisGroup { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06000DAE RID: 3502
		[DispId(128)]
		IMsoBorder Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000DAF RID: 3503
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x06000DB0 RID: 3504
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06000DB1 RID: 3505
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DataLabels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000DB2 RID: 3506
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06000DB3 RID: 3507
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ErrorBar([In] XlErrorBarDirection Direction, [In] XlErrorBarInclude Include, [In] XlErrorBarType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Amount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MinusValues);

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06000DB4 RID: 3508
		[DispId(159)]
		IMsoErrorBars ErrorBars { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06000DB5 RID: 3509
		// (set) Token: 0x06000DB6 RID: 3510
		[DispId(182)]
		int Explosion { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06000DB7 RID: 3511
		// (set) Token: 0x06000DB8 RID: 3512
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06000DB9 RID: 3513
		// (set) Token: 0x06000DBA RID: 3514
		[DispId(263)]
		string FormulaLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06000DBB RID: 3515
		// (set) Token: 0x06000DBC RID: 3516
		[DispId(264)]
		string FormulaR1C1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06000DBD RID: 3517
		// (set) Token: 0x06000DBE RID: 3518
		[DispId(265)]
		string FormulaR1C1Local { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06000DBF RID: 3519
		// (set) Token: 0x06000DC0 RID: 3520
		[DispId(78)]
		bool HasDataLabels { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06000DC1 RID: 3521
		// (set) Token: 0x06000DC2 RID: 3522
		[DispId(160)]
		bool HasErrorBars { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06000DC3 RID: 3523
		[DispId(129)]
		IMsoInterior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06000DC4 RID: 3524
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06000DC5 RID: 3525
		// (set) Token: 0x06000DC6 RID: 3526
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06000DC7 RID: 3527
		// (set) Token: 0x06000DC8 RID: 3528
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06000DC9 RID: 3529
		// (set) Token: 0x06000DCA RID: 3530
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06000DCB RID: 3531
		// (set) Token: 0x06000DCC RID: 3532
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06000DCD RID: 3533
		// (set) Token: 0x06000DCE RID: 3534
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06000DCF RID: 3535
		// (set) Token: 0x06000DD0 RID: 3536
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06000DD1 RID: 3537
		// (set) Token: 0x06000DD2 RID: 3538
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06000DD3 RID: 3539
		// (set) Token: 0x06000DD4 RID: 3540
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000DD5 RID: 3541
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06000DD6 RID: 3542
		// (set) Token: 0x06000DD7 RID: 3543
		[DispId(161)]
		XlChartPictureType PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06000DD8 RID: 3544
		// (set) Token: 0x06000DD9 RID: 3545
		[DispId(162)]
		double PictureUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06000DDA RID: 3546
		// (set) Token: 0x06000DDB RID: 3547
		[DispId(228)]
		int PlotOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000DDC RID: 3548
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Points([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000DDD RID: 3549
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06000DDE RID: 3550
		// (set) Token: 0x06000DDF RID: 3551
		[DispId(163)]
		bool Smooth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000DE0 RID: 3552
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Trendlines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06000DE1 RID: 3553
		// (set) Token: 0x06000DE2 RID: 3554
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06000DE3 RID: 3555
		// (set) Token: 0x06000DE4 RID: 3556
		[DispId(1400)]
		XlChartType ChartType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000DE5 RID: 3557
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType);

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06000DE6 RID: 3558
		// (set) Token: 0x06000DE7 RID: 3559
		[DispId(164)]
		object Values { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06000DE8 RID: 3560
		// (set) Token: 0x06000DE9 RID: 3561
		[DispId(1111)]
		object XValues { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06000DEA RID: 3562
		// (set) Token: 0x06000DEB RID: 3563
		[DispId(1664)]
		object BubbleSizes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06000DEC RID: 3564
		// (set) Token: 0x06000DED RID: 3565
		[DispId(1403)]
		XlBarShape BarShape { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06000DEE RID: 3566
		// (set) Token: 0x06000DEF RID: 3567
		[DispId(1659)]
		bool ApplyPictToSides { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06000DF0 RID: 3568
		// (set) Token: 0x06000DF1 RID: 3569
		[DispId(1660)]
		bool ApplyPictToFront { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06000DF2 RID: 3570
		// (set) Token: 0x06000DF3 RID: 3571
		[DispId(1661)]
		bool ApplyPictToEnd { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06000DF4 RID: 3572
		// (set) Token: 0x06000DF5 RID: 3573
		[DispId(1665)]
		bool Has3DEffect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06000DF6 RID: 3574
		// (set) Token: 0x06000DF7 RID: 3575
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06000DF8 RID: 3576
		// (set) Token: 0x06000DF9 RID: 3577
		[DispId(1394)]
		bool HasLeaderLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06000DFA RID: 3578
		[DispId(1666)]
		IMsoLeaderLines LeaderLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000DFB RID: 3579
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IMsoLegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06000DFC RID: 3580
		[DispId(1610743890)]
		IMsoChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06000DFD RID: 3581
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06000DFE RID: 3582
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06000DFF RID: 3583
		// (set) Token: 0x06000E00 RID: 3584
		[DispId(2649)]
		double PictureUnit2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06000E01 RID: 3585
		[DispId(1924)]
		int PlotColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06000E02 RID: 3586
		// (set) Token: 0x06000E03 RID: 3587
		[DispId(2884)]
		int InvertColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06000E04 RID: 3588
		// (set) Token: 0x06000E05 RID: 3589
		[DispId(2885)]
		XlColorIndex InvertColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06000E06 RID: 3590
		// (set) Token: 0x06000E07 RID: 3591
		[DispId(2887)]
		bool IsFiltered { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
