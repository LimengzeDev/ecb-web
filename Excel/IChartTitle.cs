using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200015F RID: 351
	[TypeLibType(4112)]
	[Guid("00020849-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartTitle
	{
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06001824 RID: 6180
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06001825 RID: 6181
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06001826 RID: 6182
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06001827 RID: 6183
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001828 RID: 6184
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06001829 RID: 6185
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600182A RID: 6186
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x0600182B RID: 6187
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x0600182C RID: 6188
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600182D RID: 6189
		// (set) Token: 0x0600182E RID: 6190
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x0600182F RID: 6191
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001830 RID: 6192
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06001831 RID: 6193
		// (set) Token: 0x06001832 RID: 6194
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06001833 RID: 6195
		// (set) Token: 0x06001834 RID: 6196
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06001835 RID: 6197
		// (set) Token: 0x06001836 RID: 6198
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06001837 RID: 6199
		// (set) Token: 0x06001838 RID: 6200
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06001839 RID: 6201
		// (set) Token: 0x0600183A RID: 6202
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x0600183B RID: 6203
		// (set) Token: 0x0600183C RID: 6204
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x0600183D RID: 6205
		// (set) Token: 0x0600183E RID: 6206
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x0600183F RID: 6207
		// (set) Token: 0x06001840 RID: 6208
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06001841 RID: 6209
		// (set) Token: 0x06001842 RID: 6210
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
