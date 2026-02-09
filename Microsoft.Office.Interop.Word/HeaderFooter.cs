using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013B RID: 315
	[TypeLibType(4288)]
	[DefaultMember("Range")]
	[Guid("00020985-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HeaderFooter
	{
		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06000D53 RID: 3411
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06000D54 RID: 3412
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06000D55 RID: 3413
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06000D56 RID: 3414
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06000D57 RID: 3415
		[DispId(2)]
		WdHeaderFooterIndex Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06000D58 RID: 3416
		[DispId(3)]
		bool IsHeader { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06000D59 RID: 3417
		// (set) Token: 0x06000D5A RID: 3418
		[DispId(4)]
		bool Exists { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06000D5B RID: 3419
		[DispId(5)]
		PageNumbers PageNumbers { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06000D5C RID: 3420
		// (set) Token: 0x06000D5D RID: 3421
		[DispId(6)]
		bool LinkToPrevious { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06000D5E RID: 3422
		[DispId(7)]
		Shapes Shapes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
