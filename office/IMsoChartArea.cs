using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A1 RID: 417
	[TypeLibType(4304)]
	[Guid("000C1728-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoChartArea
	{
		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06000CCC RID: 3276
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000CCD RID: 3277
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06000CCE RID: 3278
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06000CCF RID: 3279
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000CD0 RID: 3280
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x06000CD1 RID: 3281
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x06000CD2 RID: 3282
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06000CD3 RID: 3283
		[DispId(146)]
		ChartFont Font { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06000CD4 RID: 3284
		// (set) Token: 0x06000CD5 RID: 3285
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000CD6 RID: 3286
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06000CD7 RID: 3287
		// (set) Token: 0x06000CD8 RID: 3288
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06000CD9 RID: 3289
		[DispId(129)]
		IMsoInterior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06000CDA RID: 3290
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06000CDB RID: 3291
		// (set) Token: 0x06000CDC RID: 3292
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06000CDD RID: 3293
		// (set) Token: 0x06000CDE RID: 3294
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06000CDF RID: 3295
		// (set) Token: 0x06000CE0 RID: 3296
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06000CE1 RID: 3297
		// (set) Token: 0x06000CE2 RID: 3298
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06000CE3 RID: 3299
		[DispId(1610743831)]
		IMsoChartFormat Format { [DispId(1610743831)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06000CE4 RID: 3300
		// (set) Token: 0x06000CE5 RID: 3301
		[DispId(1610743832)]
		bool RoundedCorners { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06000CE6 RID: 3302
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06000CE7 RID: 3303
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
