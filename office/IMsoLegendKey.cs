using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001AD RID: 429
	[Guid("000C171E-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMsoLegendKey
	{
		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06000D79 RID: 3449
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06000D7A RID: 3450
		[DispId(128)]
		IMsoBorder Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000D7B RID: 3451
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x06000D7C RID: 3452
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06000D7D RID: 3453
		[DispId(129)]
		IMsoInterior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06000D7E RID: 3454
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000D7F RID: 3455
		// (set) Token: 0x06000D80 RID: 3456
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000D81 RID: 3457
		// (set) Token: 0x06000D82 RID: 3458
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000D83 RID: 3459
		// (set) Token: 0x06000D84 RID: 3460
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06000D85 RID: 3461
		// (set) Token: 0x06000D86 RID: 3462
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06000D87 RID: 3463
		// (set) Token: 0x06000D88 RID: 3464
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06000D89 RID: 3465
		// (set) Token: 0x06000D8A RID: 3466
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06000D8B RID: 3467
		// (set) Token: 0x06000D8C RID: 3468
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06000D8D RID: 3469
		// (set) Token: 0x06000D8E RID: 3470
		[DispId(161)]
		int PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06000D8F RID: 3471
		// (set) Token: 0x06000D90 RID: 3472
		[DispId(162)]
		double PictureUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D91 RID: 3473
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06000D92 RID: 3474
		// (set) Token: 0x06000D93 RID: 3475
		[DispId(163)]
		bool Smooth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06000D94 RID: 3476
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06000D95 RID: 3477
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06000D96 RID: 3478
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06000D97 RID: 3479
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06000D98 RID: 3480
		// (set) Token: 0x06000D99 RID: 3481
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06000D9A RID: 3482
		[DispId(1610743841)]
		IMsoChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06000D9B RID: 3483
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06000D9C RID: 3484
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06000D9D RID: 3485
		// (set) Token: 0x06000D9E RID: 3486
		[DispId(2649)]
		double PictureUnit2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
