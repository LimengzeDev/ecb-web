using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000160 RID: 352
	[Guid("0002084A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAxisTitle
	{
		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06001843 RID: 6211
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001844 RID: 6212
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001845 RID: 6213
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001846 RID: 6214
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001847 RID: 6215
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06001848 RID: 6216
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001849 RID: 6217
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x0600184A RID: 6218
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600184B RID: 6219
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600184C RID: 6220
		// (set) Token: 0x0600184D RID: 6221
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600184E RID: 6222
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x0600184F RID: 6223
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001850 RID: 6224
		// (set) Token: 0x06001851 RID: 6225
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06001852 RID: 6226
		// (set) Token: 0x06001853 RID: 6227
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06001854 RID: 6228
		// (set) Token: 0x06001855 RID: 6229
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001856 RID: 6230
		// (set) Token: 0x06001857 RID: 6231
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06001858 RID: 6232
		// (set) Token: 0x06001859 RID: 6233
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x0600185A RID: 6234
		// (set) Token: 0x0600185B RID: 6235
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x0600185C RID: 6236
		// (set) Token: 0x0600185D RID: 6237
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x0600185E RID: 6238
		// (set) Token: 0x0600185F RID: 6239
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06001860 RID: 6240
		// (set) Token: 0x06001861 RID: 6241
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
