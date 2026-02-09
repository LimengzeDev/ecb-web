using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013F RID: 319
	[Guid("00020989-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Subdocument
	{
		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06000D8D RID: 3469
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06000D8E RID: 3470
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06000D8F RID: 3471
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06000D90 RID: 3472
		// (set) Token: 0x06000D91 RID: 3473
		[DispId(1)]
		bool Locked { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06000D92 RID: 3474
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06000D93 RID: 3475
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06000D94 RID: 3476
		[DispId(4)]
		string Path { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06000D95 RID: 3477
		[DispId(5)]
		bool HasFile { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06000D96 RID: 3478
		[DispId(6)]
		int Level { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D97 RID: 3479
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000D98 RID: 3480
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000D99 RID: 3481
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();
	}
}
