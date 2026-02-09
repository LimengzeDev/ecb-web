using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013D RID: 317
	[TypeLibType(4288)]
	[Guid("00020987-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PageNumber
	{
		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06000D76 RID: 3446
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06000D77 RID: 3447
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06000D78 RID: 3448
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06000D79 RID: 3449
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06000D7A RID: 3450
		// (set) Token: 0x06000D7B RID: 3451
		[DispId(3)]
		WdPageNumberAlignment Alignment { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D7C RID: 3452
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000D7D RID: 3453
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000D7E RID: 3454
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000D7F RID: 3455
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
