using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200016E RID: 366
	[TypeLibType(4112)]
	[Guid("000208BE-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ITrendline
	{
		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x060019E2 RID: 6626
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x060019E3 RID: 6627
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060019E4 RID: 6628
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x060019E5 RID: 6629
		// (set) Token: 0x060019E6 RID: 6630
		[DispId(185)]
		int Backward { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x060019E7 RID: 6631
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019E8 RID: 6632
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x060019E9 RID: 6633
		[DispId(158)]
		DataLabel DataLabel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019EA RID: 6634
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x060019EB RID: 6635
		// (set) Token: 0x060019EC RID: 6636
		[DispId(190)]
		bool DisplayEquation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x060019ED RID: 6637
		// (set) Token: 0x060019EE RID: 6638
		[DispId(189)]
		bool DisplayRSquared { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x060019EF RID: 6639
		// (set) Token: 0x060019F0 RID: 6640
		[DispId(191)]
		int Forward { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x060019F1 RID: 6641
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x060019F2 RID: 6642
		// (set) Token: 0x060019F3 RID: 6643
		[DispId(186)]
		double Intercept { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x060019F4 RID: 6644
		// (set) Token: 0x060019F5 RID: 6645
		[DispId(187)]
		bool InterceptIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x060019F6 RID: 6646
		// (set) Token: 0x060019F7 RID: 6647
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x060019F8 RID: 6648
		// (set) Token: 0x060019F9 RID: 6649
		[DispId(188)]
		bool NameIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x060019FA RID: 6650
		// (set) Token: 0x060019FB RID: 6651
		[DispId(192)]
		int Order { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x060019FC RID: 6652
		// (set) Token: 0x060019FD RID: 6653
		[DispId(184)]
		int Period { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060019FE RID: 6654
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x060019FF RID: 6655
		// (set) Token: 0x06001A00 RID: 6656
		[DispId(108)]
		XlTrendlineType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
