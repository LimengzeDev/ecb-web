using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200024A RID: 586
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00020859-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ChartGroup
	{
		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x06003275 RID: 12917
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x06003276 RID: 12918
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x06003277 RID: 12919
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x06003278 RID: 12920
		// (set) Token: 0x06003279 RID: 12921
		[DispId(47)]
		XlAxisGroup AxisGroup { [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x0600327A RID: 12922
		// (set) Token: 0x0600327B RID: 12923
		[DispId(1126)]
		int DoughnutHoleSize { [DispId(1126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x0600327C RID: 12924
		[DispId(141)]
		DownBars DownBars { [DispId(141)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x0600327D RID: 12925
		[DispId(142)]
		DropLines DropLines { [DispId(142)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x0600327E RID: 12926
		// (set) Token: 0x0600327F RID: 12927
		[DispId(63)]
		int FirstSliceAngle { [DispId(63)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(63)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x06003280 RID: 12928
		// (set) Token: 0x06003281 RID: 12929
		[DispId(51)]
		int GapWidth { [DispId(51)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x06003282 RID: 12930
		// (set) Token: 0x06003283 RID: 12931
		[DispId(61)]
		bool HasDropLines { [DispId(61)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x06003284 RID: 12932
		// (set) Token: 0x06003285 RID: 12933
		[DispId(62)]
		bool HasHiLoLines { [DispId(62)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(62)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x06003286 RID: 12934
		// (set) Token: 0x06003287 RID: 12935
		[DispId(64)]
		bool HasRadarAxisLabels { [DispId(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x06003288 RID: 12936
		// (set) Token: 0x06003289 RID: 12937
		[DispId(65)]
		bool HasSeriesLines { [DispId(65)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(65)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x0600328A RID: 12938
		// (set) Token: 0x0600328B RID: 12939
		[DispId(66)]
		bool HasUpDownBars { [DispId(66)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x0600328C RID: 12940
		[DispId(143)]
		HiLoLines HiLoLines { [DispId(143)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x0600328D RID: 12941
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x0600328E RID: 12942
		// (set) Token: 0x0600328F RID: 12943
		[DispId(56)]
		int Overlap { [DispId(56)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x06003290 RID: 12944
		[DispId(144)]
		TickLabels RadarAxisLabels { [DispId(144)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003291 RID: 12945
		[DispId(68)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x06003292 RID: 12946
		[DispId(145)]
		SeriesLines SeriesLines { [DispId(145)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x06003293 RID: 12947
		// (set) Token: 0x06003294 RID: 12948
		[DispId(109)]
		int SubType { [TypeLibFunc(64)] [DispId(109)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(109)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x06003295 RID: 12949
		// (set) Token: 0x06003296 RID: 12950
		[DispId(108)]
		int Type { [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x06003297 RID: 12951
		[DispId(140)]
		UpBars UpBars { [DispId(140)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x06003298 RID: 12952
		// (set) Token: 0x06003299 RID: 12953
		[DispId(60)]
		bool VaryByCategories { [DispId(60)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x0600329A RID: 12954
		// (set) Token: 0x0600329B RID: 12955
		[DispId(1652)]
		XlSizeRepresents SizeRepresents { [DispId(1652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x0600329C RID: 12956
		// (set) Token: 0x0600329D RID: 12957
		[DispId(1653)]
		int BubbleScale { [DispId(1653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x0600329E RID: 12958
		// (set) Token: 0x0600329F RID: 12959
		[DispId(1654)]
		bool ShowNegativeBubbles { [DispId(1654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x060032A0 RID: 12960
		// (set) Token: 0x060032A1 RID: 12961
		[DispId(1655)]
		XlChartSplitType SplitType { [DispId(1655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x060032A2 RID: 12962
		// (set) Token: 0x060032A3 RID: 12963
		[DispId(1656)]
		object SplitValue { [DispId(1656)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1656)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x060032A4 RID: 12964
		// (set) Token: 0x060032A5 RID: 12965
		[DispId(1657)]
		int SecondPlotSize { [DispId(1657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x060032A6 RID: 12966
		// (set) Token: 0x060032A7 RID: 12967
		[DispId(1658)]
		bool Has3DShading { [DispId(1658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
