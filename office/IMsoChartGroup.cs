using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001C1 RID: 449
	[TypeLibType(4304)]
	[Guid("000C1727-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoChartGroup
	{
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001025 RID: 4133
		// (set) Token: 0x06001024 RID: 4132
		[DispId(1610743808)]
		int AxisGroup { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001027 RID: 4135
		// (set) Token: 0x06001026 RID: 4134
		[DispId(1610743810)]
		int DoughnutHoleSize { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001028 RID: 4136
		[DispId(1610743812)]
		IMsoDownBars DownBars { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001029 RID: 4137
		[DispId(1610743813)]
		IMsoDropLines DropLines { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x0600102B RID: 4139
		// (set) Token: 0x0600102A RID: 4138
		[DispId(1610743814)]
		int FirstSliceAngle { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x0600102D RID: 4141
		// (set) Token: 0x0600102C RID: 4140
		[DispId(1610743816)]
		int GapWidth { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600102F RID: 4143
		// (set) Token: 0x0600102E RID: 4142
		[DispId(1610743818)]
		bool HasDropLines { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001031 RID: 4145
		// (set) Token: 0x06001030 RID: 4144
		[DispId(1610743820)]
		bool HasHiLoLines { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001033 RID: 4147
		// (set) Token: 0x06001032 RID: 4146
		[DispId(1610743822)]
		bool HasRadarAxisLabels { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001035 RID: 4149
		// (set) Token: 0x06001034 RID: 4148
		[DispId(1610743824)]
		bool HasSeriesLines { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001037 RID: 4151
		// (set) Token: 0x06001036 RID: 4150
		[DispId(1610743826)]
		bool HasUpDownBars { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001038 RID: 4152
		[DispId(1610743828)]
		IMsoHiLoLines HiLoLines { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001039 RID: 4153
		[DispId(1610743829)]
		int Index { [DispId(1610743829)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600103B RID: 4155
		// (set) Token: 0x0600103A RID: 4154
		[DispId(1610743830)]
		int Overlap { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600103C RID: 4156
		[DispId(1610743832)]
		object RadarAxisLabels { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600103D RID: 4157
		[DispId(1610743833)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x0600103E RID: 4158
		[DispId(1610743834)]
		IMsoSeriesLines SeriesLines { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001040 RID: 4160
		// (set) Token: 0x0600103F RID: 4159
		[DispId(1610743835)]
		int SubType { [DispId(1610743835)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001042 RID: 4162
		// (set) Token: 0x06001041 RID: 4161
		[DispId(1610743837)]
		int Type { [DispId(1610743837)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1610743837)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001043 RID: 4163
		[DispId(1610743839)]
		IMsoUpBars UpBars { [DispId(1610743839)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001045 RID: 4165
		// (set) Token: 0x06001044 RID: 4164
		[DispId(1610743840)]
		bool VaryByCategories { [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001046 RID: 4166
		// (set) Token: 0x06001047 RID: 4167
		[DispId(1610743842)]
		XlSizeRepresents SizeRepresents { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06001049 RID: 4169
		// (set) Token: 0x06001048 RID: 4168
		[DispId(1610743844)]
		int BubbleScale { [DispId(1610743844)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743844)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600104B RID: 4171
		// (set) Token: 0x0600104A RID: 4170
		[DispId(1610743846)]
		bool ShowNegativeBubbles { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x0600104D RID: 4173
		// (set) Token: 0x0600104C RID: 4172
		[DispId(1610743848)]
		XlChartSplitType SplitType { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x0600104E RID: 4174
		// (set) Token: 0x0600104F RID: 4175
		[DispId(1610743850)]
		object SplitValue { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001050 RID: 4176
		// (set) Token: 0x06001051 RID: 4177
		[DispId(1610743852)]
		int SecondPlotSize { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001052 RID: 4178
		// (set) Token: 0x06001053 RID: 4179
		[DispId(1610743854)]
		bool Has3DShading { [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001054 RID: 4180
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001055 RID: 4181
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001056 RID: 4182
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001057 RID: 4183
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CategoryCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001058 RID: 4184
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object FullCategoryCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);
	}
}
