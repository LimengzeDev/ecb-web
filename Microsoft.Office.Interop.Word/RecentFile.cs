using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D0 RID: 208
	[Guid("00020964-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[ComImport]
	public interface RecentFile
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600030A RID: 778
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600030B RID: 779
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600030C RID: 780
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600030D RID: 781
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600030E RID: 782
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600030F RID: 783
		// (set) Token: 0x06000310 RID: 784
		[DispId(2)]
		bool ReadOnly { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000311 RID: 785
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000312 RID: 786
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();

		// Token: 0x06000313 RID: 787
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
