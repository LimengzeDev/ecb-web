using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000230 RID: 560
	[Guid("BF043168-F4DE-4E7C-B206-741A8B3EF71A")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EndnoteOptions
	{
		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06001A8A RID: 6794
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06001A8B RID: 6795
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06001A8C RID: 6796
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06001A8D RID: 6797
		// (set) Token: 0x06001A8E RID: 6798
		[DispId(100)]
		WdEndnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06001A8F RID: 6799
		// (set) Token: 0x06001A90 RID: 6800
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06001A91 RID: 6801
		// (set) Token: 0x06001A92 RID: 6802
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06001A93 RID: 6803
		// (set) Token: 0x06001A94 RID: 6804
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
