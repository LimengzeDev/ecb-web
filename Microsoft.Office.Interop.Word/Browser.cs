using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000107 RID: 263
	[Guid("0002092E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Browser
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000949 RID: 2377
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x0600094A RID: 2378
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x0600094B RID: 2379
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x0600094C RID: 2380
		// (set) Token: 0x0600094D RID: 2381
		[DispId(1)]
		WdBrowseTarget Target { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600094E RID: 2382
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Next();

		// Token: 0x0600094F RID: 2383
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Previous();
	}
}
