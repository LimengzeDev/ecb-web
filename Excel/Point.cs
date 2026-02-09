using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200024E RID: 590
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002086A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Point
	{
		// Token: 0x170018FA RID: 6394
		// (get) Token: 0x060032BA RID: 12986
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018FB RID: 6395
		// (get) Token: 0x060032BB RID: 12987
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018FC RID: 6396
		// (get) Token: 0x060032BC RID: 12988
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060032BD RID: 12989
		[DispId(151)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x170018FD RID: 6397
		// (get) Token: 0x060032BE RID: 12990
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060032BF RID: 12991
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060032C0 RID: 12992
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x170018FE RID: 6398
		// (get) Token: 0x060032C1 RID: 12993
		[DispId(158)]
		DataLabel DataLabel { [DispId(158)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060032C2 RID: 12994
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170018FF RID: 6399
		// (get) Token: 0x060032C3 RID: 12995
		// (set) Token: 0x060032C4 RID: 12996
		[DispId(182)]
		int Explosion { [DispId(182)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(182)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001900 RID: 6400
		// (get) Token: 0x060032C5 RID: 12997
		// (set) Token: 0x060032C6 RID: 12998
		[DispId(77)]
		bool HasDataLabel { [DispId(77)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001901 RID: 6401
		// (get) Token: 0x060032C7 RID: 12999
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001902 RID: 6402
		// (get) Token: 0x060032C8 RID: 13000
		// (set) Token: 0x060032C9 RID: 13001
		[DispId(132)]
		bool InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001903 RID: 6403
		// (get) Token: 0x060032CA RID: 13002
		// (set) Token: 0x060032CB RID: 13003
		[DispId(73)]
		int MarkerBackgroundColor { [DispId(73)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x060032CC RID: 13004
		// (set) Token: 0x060032CD RID: 13005
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [DispId(74)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x060032CE RID: 13006
		// (set) Token: 0x060032CF RID: 13007
		[DispId(75)]
		int MarkerForegroundColor { [DispId(75)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x060032D0 RID: 13008
		// (set) Token: 0x060032D1 RID: 13009
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [DispId(76)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x060032D2 RID: 13010
		// (set) Token: 0x060032D3 RID: 13011
		[DispId(231)]
		int MarkerSize { [DispId(231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x060032D4 RID: 13012
		// (set) Token: 0x060032D5 RID: 13013
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [DispId(72)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060032D6 RID: 13014
		[DispId(211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x060032D7 RID: 13015
		// (set) Token: 0x060032D8 RID: 13016
		[DispId(161)]
		XlChartPictureType PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x060032D9 RID: 13017
		// (set) Token: 0x060032DA RID: 13018
		[DispId(162)]
		int PictureUnit { [DispId(162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060032DB RID: 13019
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x060032DC RID: 13020
		// (set) Token: 0x060032DD RID: 13021
		[DispId(1659)]
		bool ApplyPictToSides { [DispId(1659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x060032DE RID: 13022
		// (set) Token: 0x060032DF RID: 13023
		[DispId(1660)]
		bool ApplyPictToFront { [DispId(1660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x060032E0 RID: 13024
		// (set) Token: 0x060032E1 RID: 13025
		[DispId(1661)]
		bool ApplyPictToEnd { [DispId(1661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x060032E2 RID: 13026
		// (set) Token: 0x060032E3 RID: 13027
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x060032E4 RID: 13028
		// (set) Token: 0x060032E5 RID: 13029
		[DispId(1662)]
		bool SecondaryPlot { [DispId(1662)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1662)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x060032E6 RID: 13030
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060032E7 RID: 13031
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);
	}
}
