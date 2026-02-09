using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200016C RID: 364
	[Guid("000208BC-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ILegendKey
	{
		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x060019B8 RID: 6584
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x060019B9 RID: 6585
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x060019BA RID: 6586
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x060019BB RID: 6587
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019BC RID: 6588
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060019BD RID: 6589
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x060019BE RID: 6590
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x060019BF RID: 6591
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x060019C0 RID: 6592
		// (set) Token: 0x060019C1 RID: 6593
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x060019C2 RID: 6594
		// (set) Token: 0x060019C3 RID: 6595
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x060019C4 RID: 6596
		// (set) Token: 0x060019C5 RID: 6597
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060019C6 RID: 6598
		// (set) Token: 0x060019C7 RID: 6599
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060019C8 RID: 6600
		// (set) Token: 0x060019C9 RID: 6601
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060019CA RID: 6602
		// (set) Token: 0x060019CB RID: 6603
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060019CC RID: 6604
		// (set) Token: 0x060019CD RID: 6605
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060019CE RID: 6606
		// (set) Token: 0x060019CF RID: 6607
		[DispId(161)]
		int PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060019D0 RID: 6608
		// (set) Token: 0x060019D1 RID: 6609
		[DispId(162)]
		int PictureUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060019D2 RID: 6610
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060019D3 RID: 6611
		// (set) Token: 0x060019D4 RID: 6612
		[DispId(163)]
		bool Smooth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060019D5 RID: 6613
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060019D6 RID: 6614
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060019D7 RID: 6615
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060019D8 RID: 6616
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060019D9 RID: 6617
		// (set) Token: 0x060019DA RID: 6618
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
