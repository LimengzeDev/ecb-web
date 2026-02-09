using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001BC RID: 444
	[Guid("6EA00553-9439-4D5A-B1E6-DC15A54DA8B2")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoDisplayUnitLabel : IMsoChartTitle
	{
		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06000FCC RID: 4044
		// (set) Token: 0x06000FCB RID: 4043
		[DispId(1610743808)]
		string Caption { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06000FCD RID: 4045
		[DispId(1610743810)]
		IMsoCharacters Characters { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06000FCE RID: 4046
		[DispId(1610743811)]
		ChartFont Font { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06000FD0 RID: 4048
		// (set) Token: 0x06000FCF RID: 4047
		[DispId(1610743812)]
		object HorizontalAlignment { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06000FD1 RID: 4049
		// (set) Token: 0x06000FD2 RID: 4050
		[DispId(1610743814)]
		double Left { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06000FD4 RID: 4052
		// (set) Token: 0x06000FD3 RID: 4051
		[DispId(1610743816)]
		object Orientation { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06000FD5 RID: 4053
		// (set) Token: 0x06000FD6 RID: 4054
		[DispId(1610743818)]
		bool Shadow { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06000FD8 RID: 4056
		// (set) Token: 0x06000FD7 RID: 4055
		[DispId(1610743820)]
		string Text { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06000FD9 RID: 4057
		// (set) Token: 0x06000FDA RID: 4058
		[DispId(1610743822)]
		double Top { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06000FDC RID: 4060
		// (set) Token: 0x06000FDB RID: 4059
		[DispId(1610743824)]
		object VerticalAlignment { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06000FDD RID: 4061
		// (set) Token: 0x06000FDE RID: 4062
		[DispId(1610743826)]
		int ReadingOrder { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06000FE0 RID: 4064
		// (set) Token: 0x06000FDF RID: 4063
		[DispId(1610743828)]
		object AutoScaleFont { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06000FE1 RID: 4065
		[DispId(1610743830)]
		IMsoInterior Interior { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06000FE2 RID: 4066
		[DispId(1610743831)]
		ChartFillFormat Fill { [DispId(1610743831)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000FE3 RID: 4067
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06000FE4 RID: 4068
		[DispId(1610743833)]
		IMsoBorder Border { [DispId(1610743833)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06000FE5 RID: 4069
		[DispId(1610743834)]
		string Name { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06000FE6 RID: 4070
		[DispId(1610743835)]
		object Parent { [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000FE7 RID: 4071
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06000FE8 RID: 4072
		// (set) Token: 0x06000FE9 RID: 4073
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06000FEA RID: 4074
		// (set) Token: 0x06000FEB RID: 4075
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06000FEC RID: 4076
		[DispId(1610743841)]
		IMsoChartFormat Format { [DispId(1610743841)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06000FED RID: 4077
		[DispId(1610743842)]
		double Height { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06000FEE RID: 4078
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06000FEF RID: 4079
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06000FF0 RID: 4080
		[DispId(1610743845)]
		double Width { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06000FF2 RID: 4082
		// (set) Token: 0x06000FF1 RID: 4081
		[DispId(1610743846)]
		string Formula { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06000FF4 RID: 4084
		// (set) Token: 0x06000FF3 RID: 4083
		[DispId(1610743848)]
		string FormulaR1C1 { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06000FF6 RID: 4086
		// (set) Token: 0x06000FF5 RID: 4085
		[DispId(1610743850)]
		string FormulaLocal { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06000FF8 RID: 4088
		// (set) Token: 0x06000FF7 RID: 4087
		[DispId(1610743852)]
		string FormulaR1C1Local { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
