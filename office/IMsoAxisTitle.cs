using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001BB RID: 443
	[Guid("ABFA087C-F703-4D53-946E-37FF82B2C994")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoAxisTitle : IMsoChartTitle
	{
		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06000F9E RID: 3998
		// (set) Token: 0x06000F9D RID: 3997
		[DispId(1610743808)]
		string Caption { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06000F9F RID: 3999
		[DispId(1610743810)]
		IMsoCharacters Characters { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06000FA0 RID: 4000
		[DispId(1610743811)]
		ChartFont Font { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06000FA2 RID: 4002
		// (set) Token: 0x06000FA1 RID: 4001
		[DispId(1610743812)]
		object HorizontalAlignment { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06000FA3 RID: 4003
		// (set) Token: 0x06000FA4 RID: 4004
		[DispId(1610743814)]
		double Left { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06000FA6 RID: 4006
		// (set) Token: 0x06000FA5 RID: 4005
		[DispId(1610743816)]
		object Orientation { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06000FA7 RID: 4007
		// (set) Token: 0x06000FA8 RID: 4008
		[DispId(1610743818)]
		bool Shadow { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06000FAA RID: 4010
		// (set) Token: 0x06000FA9 RID: 4009
		[DispId(1610743820)]
		string Text { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06000FAB RID: 4011
		// (set) Token: 0x06000FAC RID: 4012
		[DispId(1610743822)]
		double Top { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06000FAE RID: 4014
		// (set) Token: 0x06000FAD RID: 4013
		[DispId(1610743824)]
		object VerticalAlignment { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06000FAF RID: 4015
		// (set) Token: 0x06000FB0 RID: 4016
		[DispId(1610743826)]
		int ReadingOrder { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06000FB2 RID: 4018
		// (set) Token: 0x06000FB1 RID: 4017
		[DispId(1610743828)]
		object AutoScaleFont { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06000FB3 RID: 4019
		[DispId(1610743830)]
		IMsoInterior Interior { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06000FB4 RID: 4020
		[DispId(1610743831)]
		ChartFillFormat Fill { [DispId(1610743831)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000FB5 RID: 4021
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06000FB6 RID: 4022
		[DispId(1610743833)]
		IMsoBorder Border { [DispId(1610743833)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06000FB7 RID: 4023
		[DispId(1610743834)]
		string Name { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06000FB8 RID: 4024
		[DispId(1610743835)]
		object Parent { [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000FB9 RID: 4025
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06000FBA RID: 4026
		// (set) Token: 0x06000FBB RID: 4027
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06000FBC RID: 4028
		// (set) Token: 0x06000FBD RID: 4029
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06000FBE RID: 4030
		[DispId(1610743841)]
		IMsoChartFormat Format { [DispId(1610743841)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06000FBF RID: 4031
		[DispId(1610743842)]
		double Height { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06000FC0 RID: 4032
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06000FC1 RID: 4033
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06000FC2 RID: 4034
		[DispId(1610743845)]
		double Width { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06000FC4 RID: 4036
		// (set) Token: 0x06000FC3 RID: 4035
		[DispId(1610743846)]
		string Formula { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06000FC6 RID: 4038
		// (set) Token: 0x06000FC5 RID: 4037
		[DispId(1610743848)]
		string FormulaR1C1 { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06000FC8 RID: 4040
		// (set) Token: 0x06000FC7 RID: 4039
		[DispId(1610743850)]
		string FormulaLocal { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06000FCA RID: 4042
		// (set) Token: 0x06000FC9 RID: 4041
		[DispId(1610743852)]
		string FormulaR1C1Local { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
