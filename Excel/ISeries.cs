using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000166 RID: 358
	[Guid("0002086B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISeries
	{
		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060018D5 RID: 6357
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060018D6 RID: 6358
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x060018D7 RID: 6359
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060018D8 RID: 6360
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060018D9 RID: 6361
		// (set) Token: 0x060018DA RID: 6362
		[DispId(47)]
		XlAxisGroup AxisGroup { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060018DB RID: 6363
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060018DC RID: 6364
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060018DD RID: 6365
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x060018DE RID: 6366
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DataLabels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060018DF RID: 6367
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060018E0 RID: 6368
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ErrorBar([In] XlErrorBarDirection Direction, [In] XlErrorBarInclude Include, [In] XlErrorBarType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Amount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MinusValues);

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060018E1 RID: 6369
		[DispId(159)]
		ErrorBars ErrorBars { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060018E2 RID: 6370
		// (set) Token: 0x060018E3 RID: 6371
		[DispId(182)]
		int Explosion { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060018E4 RID: 6372
		// (set) Token: 0x060018E5 RID: 6373
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060018E6 RID: 6374
		// (set) Token: 0x060018E7 RID: 6375
		[DispId(263)]
		string FormulaLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060018E8 RID: 6376
		// (set) Token: 0x060018E9 RID: 6377
		[DispId(264)]
		string FormulaR1C1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060018EA RID: 6378
		// (set) Token: 0x060018EB RID: 6379
		[DispId(265)]
		string FormulaR1C1Local { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060018EC RID: 6380
		// (set) Token: 0x060018ED RID: 6381
		[DispId(78)]
		bool HasDataLabels { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060018EE RID: 6382
		// (set) Token: 0x060018EF RID: 6383
		[DispId(160)]
		bool HasErrorBars { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060018F0 RID: 6384
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060018F1 RID: 6385
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060018F2 RID: 6386
		// (set) Token: 0x060018F3 RID: 6387
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060018F4 RID: 6388
		// (set) Token: 0x060018F5 RID: 6389
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060018F6 RID: 6390
		// (set) Token: 0x060018F7 RID: 6391
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060018F8 RID: 6392
		// (set) Token: 0x060018F9 RID: 6393
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060018FA RID: 6394
		// (set) Token: 0x060018FB RID: 6395
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060018FC RID: 6396
		// (set) Token: 0x060018FD RID: 6397
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060018FE RID: 6398
		// (set) Token: 0x060018FF RID: 6399
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06001900 RID: 6400
		// (set) Token: 0x06001901 RID: 6401
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001902 RID: 6402
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06001903 RID: 6403
		// (set) Token: 0x06001904 RID: 6404
		[DispId(161)]
		XlChartPictureType PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06001905 RID: 6405
		// (set) Token: 0x06001906 RID: 6406
		[DispId(162)]
		int PictureUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06001907 RID: 6407
		// (set) Token: 0x06001908 RID: 6408
		[DispId(228)]
		int PlotOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001909 RID: 6409
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Points([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600190A RID: 6410
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x0600190B RID: 6411
		// (set) Token: 0x0600190C RID: 6412
		[DispId(163)]
		bool Smooth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600190D RID: 6413
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Trendlines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x0600190E RID: 6414
		// (set) Token: 0x0600190F RID: 6415
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06001910 RID: 6416
		// (set) Token: 0x06001911 RID: 6417
		[DispId(1400)]
		XlChartType ChartType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001912 RID: 6418
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType);

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06001913 RID: 6419
		// (set) Token: 0x06001914 RID: 6420
		[DispId(164)]
		object Values { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06001915 RID: 6421
		// (set) Token: 0x06001916 RID: 6422
		[DispId(1111)]
		object XValues { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06001917 RID: 6423
		// (set) Token: 0x06001918 RID: 6424
		[DispId(1664)]
		object BubbleSizes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06001919 RID: 6425
		// (set) Token: 0x0600191A RID: 6426
		[DispId(1403)]
		XlBarShape BarShape { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x0600191B RID: 6427
		// (set) Token: 0x0600191C RID: 6428
		[DispId(1659)]
		bool ApplyPictToSides { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x0600191D RID: 6429
		// (set) Token: 0x0600191E RID: 6430
		[DispId(1660)]
		bool ApplyPictToFront { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x0600191F RID: 6431
		// (set) Token: 0x06001920 RID: 6432
		[DispId(1661)]
		bool ApplyPictToEnd { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06001921 RID: 6433
		// (set) Token: 0x06001922 RID: 6434
		[DispId(1665)]
		bool Has3DEffect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06001923 RID: 6435
		// (set) Token: 0x06001924 RID: 6436
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06001925 RID: 6437
		// (set) Token: 0x06001926 RID: 6438
		[DispId(1394)]
		bool HasLeaderLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06001927 RID: 6439
		[DispId(1666)]
		LeaderLines LeaderLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001928 RID: 6440
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);
	}
}
