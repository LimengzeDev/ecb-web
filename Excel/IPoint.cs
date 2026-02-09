using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000165 RID: 357
	[TypeLibType(4112)]
	[Guid("0002086A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPoint
	{
		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x060018A7 RID: 6311
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x060018A8 RID: 6312
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x060018A9 RID: 6313
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060018AA RID: 6314
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x060018AB RID: 6315
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060018AC RID: 6316
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060018AD RID: 6317
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x060018AE RID: 6318
		[DispId(158)]
		DataLabel DataLabel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060018AF RID: 6319
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x060018B0 RID: 6320
		// (set) Token: 0x060018B1 RID: 6321
		[DispId(182)]
		int Explosion { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x060018B2 RID: 6322
		// (set) Token: 0x060018B3 RID: 6323
		[DispId(77)]
		bool HasDataLabel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x060018B4 RID: 6324
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x060018B5 RID: 6325
		// (set) Token: 0x060018B6 RID: 6326
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x060018B7 RID: 6327
		// (set) Token: 0x060018B8 RID: 6328
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x060018B9 RID: 6329
		// (set) Token: 0x060018BA RID: 6330
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x060018BB RID: 6331
		// (set) Token: 0x060018BC RID: 6332
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x060018BD RID: 6333
		// (set) Token: 0x060018BE RID: 6334
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060018BF RID: 6335
		// (set) Token: 0x060018C0 RID: 6336
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060018C1 RID: 6337
		// (set) Token: 0x060018C2 RID: 6338
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060018C3 RID: 6339
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060018C4 RID: 6340
		// (set) Token: 0x060018C5 RID: 6341
		[DispId(161)]
		XlChartPictureType PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060018C6 RID: 6342
		// (set) Token: 0x060018C7 RID: 6343
		[DispId(162)]
		int PictureUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060018C8 RID: 6344
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060018C9 RID: 6345
		// (set) Token: 0x060018CA RID: 6346
		[DispId(1659)]
		bool ApplyPictToSides { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060018CB RID: 6347
		// (set) Token: 0x060018CC RID: 6348
		[DispId(1660)]
		bool ApplyPictToFront { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x060018CD RID: 6349
		// (set) Token: 0x060018CE RID: 6350
		[DispId(1661)]
		bool ApplyPictToEnd { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x060018CF RID: 6351
		// (set) Token: 0x060018D0 RID: 6352
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x060018D1 RID: 6353
		// (set) Token: 0x060018D2 RID: 6354
		[DispId(1662)]
		bool SecondaryPlot { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x060018D3 RID: 6355
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060018D4 RID: 6356
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);
	}
}
