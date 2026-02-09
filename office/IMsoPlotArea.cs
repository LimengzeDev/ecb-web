using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A0 RID: 416
	[TypeLibType(4304)]
	[Guid("000C1724-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoPlotArea
	{
		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06000CB0 RID: 3248
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000CB1 RID: 3249
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06000CB2 RID: 3250
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06000CB3 RID: 3251
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000CB4 RID: 3252
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06000CB5 RID: 3253
		// (set) Token: 0x06000CB6 RID: 3254
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06000CB7 RID: 3255
		[DispId(129)]
		IMsoInterior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06000CB8 RID: 3256
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06000CB9 RID: 3257
		// (set) Token: 0x06000CBA RID: 3258
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06000CBB RID: 3259
		// (set) Token: 0x06000CBC RID: 3260
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06000CBD RID: 3261
		// (set) Token: 0x06000CBE RID: 3262
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06000CBF RID: 3263
		// (set) Token: 0x06000CC0 RID: 3264
		[DispId(1667)]
		double InsideLeft { [DispId(1667)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1667)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06000CC1 RID: 3265
		// (set) Token: 0x06000CC2 RID: 3266
		[DispId(1668)]
		double InsideTop { [DispId(1668)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1668)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06000CC3 RID: 3267
		// (set) Token: 0x06000CC4 RID: 3268
		[DispId(1669)]
		double InsideWidth { [DispId(1669)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1669)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06000CC5 RID: 3269
		// (set) Token: 0x06000CC6 RID: 3270
		[DispId(1670)]
		double InsideHeight { [DispId(1670)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1670)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06000CC7 RID: 3271
		// (set) Token: 0x06000CC8 RID: 3272
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06000CC9 RID: 3273
		[DispId(1610743833)]
		IMsoChartFormat Format { [DispId(1610743833)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06000CCA RID: 3274
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06000CCB RID: 3275
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
