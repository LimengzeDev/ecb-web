using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001BA RID: 442
	[Guid("000C170F-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoChartTitle
	{
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06000F70 RID: 3952
		// (set) Token: 0x06000F6F RID: 3951
		[DispId(1610743808)]
		string Caption { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06000F71 RID: 3953
		[DispId(1610743810)]
		IMsoCharacters Characters { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06000F72 RID: 3954
		[DispId(1610743811)]
		ChartFont Font { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06000F74 RID: 3956
		// (set) Token: 0x06000F73 RID: 3955
		[DispId(1610743812)]
		object HorizontalAlignment { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06000F75 RID: 3957
		// (set) Token: 0x06000F76 RID: 3958
		[DispId(1610743814)]
		double Left { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06000F78 RID: 3960
		// (set) Token: 0x06000F77 RID: 3959
		[DispId(1610743816)]
		object Orientation { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06000F79 RID: 3961
		// (set) Token: 0x06000F7A RID: 3962
		[DispId(1610743818)]
		bool Shadow { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06000F7C RID: 3964
		// (set) Token: 0x06000F7B RID: 3963
		[DispId(1610743820)]
		string Text { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06000F7D RID: 3965
		// (set) Token: 0x06000F7E RID: 3966
		[DispId(1610743822)]
		double Top { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06000F80 RID: 3968
		// (set) Token: 0x06000F7F RID: 3967
		[DispId(1610743824)]
		object VerticalAlignment { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06000F81 RID: 3969
		// (set) Token: 0x06000F82 RID: 3970
		[DispId(1610743826)]
		int ReadingOrder { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06000F84 RID: 3972
		// (set) Token: 0x06000F83 RID: 3971
		[DispId(1610743828)]
		object AutoScaleFont { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06000F85 RID: 3973
		[DispId(1610743830)]
		IMsoInterior Interior { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06000F86 RID: 3974
		[DispId(1610743831)]
		ChartFillFormat Fill { [DispId(1610743831)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000F87 RID: 3975
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06000F88 RID: 3976
		[DispId(1610743833)]
		IMsoBorder Border { [DispId(1610743833)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06000F89 RID: 3977
		[DispId(1610743834)]
		string Name { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06000F8A RID: 3978
		[DispId(1610743835)]
		object Parent { [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000F8B RID: 3979
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06000F8C RID: 3980
		// (set) Token: 0x06000F8D RID: 3981
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06000F8E RID: 3982
		// (set) Token: 0x06000F8F RID: 3983
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06000F90 RID: 3984
		[DispId(1610743841)]
		IMsoChartFormat Format { [DispId(1610743841)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06000F91 RID: 3985
		[DispId(1610743842)]
		double Height { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06000F92 RID: 3986
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06000F93 RID: 3987
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06000F94 RID: 3988
		[DispId(1610743845)]
		double Width { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06000F96 RID: 3990
		// (set) Token: 0x06000F95 RID: 3989
		[DispId(1610743846)]
		string Formula { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06000F98 RID: 3992
		// (set) Token: 0x06000F97 RID: 3991
		[DispId(1610743848)]
		string FormulaR1C1 { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06000F9A RID: 3994
		// (set) Token: 0x06000F99 RID: 3993
		[DispId(1610743850)]
		string FormulaLocal { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06000F9C RID: 3996
		// (set) Token: 0x06000F9B RID: 3995
		[DispId(1610743852)]
		string FormulaR1C1Local { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
