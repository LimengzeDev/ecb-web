using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000161 RID: 353
	[TypeLibType(4112)]
	[Guid("00020859-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartGroup
	{
		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06001862 RID: 6242
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06001863 RID: 6243
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06001864 RID: 6244
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001865 RID: 6245
		// (set) Token: 0x06001866 RID: 6246
		[DispId(47)]
		XlAxisGroup AxisGroup { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001867 RID: 6247
		// (set) Token: 0x06001868 RID: 6248
		[DispId(1126)]
		int DoughnutHoleSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001869 RID: 6249
		[DispId(141)]
		DownBars DownBars { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x0600186A RID: 6250
		[DispId(142)]
		DropLines DropLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x0600186B RID: 6251
		// (set) Token: 0x0600186C RID: 6252
		[DispId(63)]
		int FirstSliceAngle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x0600186D RID: 6253
		// (set) Token: 0x0600186E RID: 6254
		[DispId(51)]
		int GapWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x0600186F RID: 6255
		// (set) Token: 0x06001870 RID: 6256
		[DispId(61)]
		bool HasDropLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06001871 RID: 6257
		// (set) Token: 0x06001872 RID: 6258
		[DispId(62)]
		bool HasHiLoLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06001873 RID: 6259
		// (set) Token: 0x06001874 RID: 6260
		[DispId(64)]
		bool HasRadarAxisLabels { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06001875 RID: 6261
		// (set) Token: 0x06001876 RID: 6262
		[DispId(65)]
		bool HasSeriesLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06001877 RID: 6263
		// (set) Token: 0x06001878 RID: 6264
		[DispId(66)]
		bool HasUpDownBars { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06001879 RID: 6265
		[DispId(143)]
		HiLoLines HiLoLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x0600187A RID: 6266
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x0600187B RID: 6267
		// (set) Token: 0x0600187C RID: 6268
		[DispId(56)]
		int Overlap { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x0600187D RID: 6269
		[DispId(144)]
		TickLabels RadarAxisLabels { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600187E RID: 6270
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x0600187F RID: 6271
		[DispId(145)]
		SeriesLines SeriesLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06001880 RID: 6272
		// (set) Token: 0x06001881 RID: 6273
		[DispId(109)]
		int SubType { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06001882 RID: 6274
		// (set) Token: 0x06001883 RID: 6275
		[DispId(108)]
		int Type { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06001884 RID: 6276
		[DispId(140)]
		UpBars UpBars { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06001885 RID: 6277
		// (set) Token: 0x06001886 RID: 6278
		[DispId(60)]
		bool VaryByCategories { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06001887 RID: 6279
		// (set) Token: 0x06001888 RID: 6280
		[DispId(1652)]
		XlSizeRepresents SizeRepresents { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06001889 RID: 6281
		// (set) Token: 0x0600188A RID: 6282
		[DispId(1653)]
		int BubbleScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x0600188B RID: 6283
		// (set) Token: 0x0600188C RID: 6284
		[DispId(1654)]
		bool ShowNegativeBubbles { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x0600188D RID: 6285
		// (set) Token: 0x0600188E RID: 6286
		[DispId(1655)]
		XlChartSplitType SplitType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x0600188F RID: 6287
		// (set) Token: 0x06001890 RID: 6288
		[DispId(1656)]
		object SplitValue { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06001891 RID: 6289
		// (set) Token: 0x06001892 RID: 6290
		[DispId(1657)]
		int SecondPlotSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06001893 RID: 6291
		// (set) Token: 0x06001894 RID: 6292
		[DispId(1658)]
		bool Has3DShading { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
