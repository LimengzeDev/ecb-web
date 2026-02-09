using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200017B RID: 379
	[Guid("000208CC-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartArea
	{
		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06001A81 RID: 6785
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06001A82 RID: 6786
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06001A83 RID: 6787
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06001A84 RID: 6788
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A85 RID: 6789
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06001A86 RID: 6790
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A87 RID: 6791
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x06001A88 RID: 6792
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x06001A89 RID: 6793
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06001A8A RID: 6794
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06001A8B RID: 6795
		// (set) Token: 0x06001A8C RID: 6796
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001A8D RID: 6797
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06001A8E RID: 6798
		// (set) Token: 0x06001A8F RID: 6799
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06001A90 RID: 6800
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06001A91 RID: 6801
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06001A92 RID: 6802
		// (set) Token: 0x06001A93 RID: 6803
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06001A94 RID: 6804
		// (set) Token: 0x06001A95 RID: 6805
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06001A96 RID: 6806
		// (set) Token: 0x06001A97 RID: 6807
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06001A98 RID: 6808
		// (set) Token: 0x06001A99 RID: 6809
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
