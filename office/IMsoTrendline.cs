using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B1 RID: 433
	[Guid("000C170E-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMsoTrendline
	{
		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06000E13 RID: 3603
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06000E14 RID: 3604
		// (set) Token: 0x06000E15 RID: 3605
		[DispId(185)]
		double Backward { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06000E16 RID: 3606
		[DispId(128)]
		IMsoBorder Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000E17 RID: 3607
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06000E18 RID: 3608
		[DispId(158)]
		IMsoDataLabel DataLabel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000E19 RID: 3609
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06000E1A RID: 3610
		// (set) Token: 0x06000E1B RID: 3611
		[DispId(190)]
		bool DisplayEquation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06000E1C RID: 3612
		// (set) Token: 0x06000E1D RID: 3613
		[DispId(189)]
		bool DisplayRSquared { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06000E1E RID: 3614
		// (set) Token: 0x06000E1F RID: 3615
		[DispId(191)]
		double Forward { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06000E20 RID: 3616
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06000E21 RID: 3617
		// (set) Token: 0x06000E22 RID: 3618
		[DispId(186)]
		double Intercept { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06000E23 RID: 3619
		// (set) Token: 0x06000E24 RID: 3620
		[DispId(187)]
		bool InterceptIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06000E25 RID: 3621
		// (set) Token: 0x06000E26 RID: 3622
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06000E27 RID: 3623
		// (set) Token: 0x06000E28 RID: 3624
		[DispId(188)]
		bool NameIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06000E29 RID: 3625
		// (set) Token: 0x06000E2A RID: 3626
		[DispId(192)]
		int Order { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06000E2B RID: 3627
		// (set) Token: 0x06000E2C RID: 3628
		[DispId(184)]
		int Period { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E2D RID: 3629
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06000E2E RID: 3630
		// (set) Token: 0x06000E2F RID: 3631
		[DispId(108)]
		XlTrendlineType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06000E30 RID: 3632
		[DispId(1610743837)]
		IMsoChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06000E31 RID: 3633
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06000E32 RID: 3634
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06000E33 RID: 3635
		// (set) Token: 0x06000E34 RID: 3636
		[DispId(2650)]
		double Backward2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06000E35 RID: 3637
		// (set) Token: 0x06000E36 RID: 3638
		[DispId(2651)]
		double Forward2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
