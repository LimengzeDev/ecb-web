using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001BD RID: 445
	[Guid("000C1726-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoTickLabels
	{
		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06000FF9 RID: 4089
		[DispId(1610743808)]
		object Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000FFA RID: 4090
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06000FFB RID: 4091
		[DispId(1610743810)]
		ChartFont Font { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06000FFC RID: 4092
		[DispId(1610743811)]
		string Name { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06000FFD RID: 4093
		// (set) Token: 0x06000FFE RID: 4094
		[DispId(1610743812)]
		string NumberFormat { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06000FFF RID: 4095
		// (set) Token: 0x06001000 RID: 4096
		[DispId(1610743814)]
		bool NumberFormatLinked { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001001 RID: 4097
		// (set) Token: 0x06001002 RID: 4098
		[DispId(1610743816)]
		object NumberFormatLocal { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001003 RID: 4099
		// (set) Token: 0x06001004 RID: 4100
		[DispId(1610743818)]
		XlTickLabelOrientation Orientation { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001005 RID: 4101
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001006 RID: 4102
		// (set) Token: 0x06001007 RID: 4103
		[DispId(1610743821)]
		int ReadingOrder { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001008 RID: 4104
		// (set) Token: 0x06001009 RID: 4105
		[DispId(1610743823)]
		object AutoScaleFont { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600100A RID: 4106
		[DispId(1610743825)]
		int Depth { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x0600100B RID: 4107
		// (set) Token: 0x0600100C RID: 4108
		[DispId(1610743826)]
		int Offset { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x0600100D RID: 4109
		// (set) Token: 0x0600100E RID: 4110
		[DispId(1610743828)]
		int Alignment { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x0600100F RID: 4111
		// (set) Token: 0x06001010 RID: 4112
		[DispId(1610743830)]
		bool MultiLevel { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001011 RID: 4113
		[DispId(1610743832)]
		IMsoChartFormat Format { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001012 RID: 4114
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001013 RID: 4115
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
