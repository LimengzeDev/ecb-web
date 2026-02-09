using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022F RID: 559
	[TypeLibType(4288)]
	[Guid("BEA85A24-D7DA-4F3D-B58C-ED90FB01D615")]
	[ComImport]
	public interface FootnoteOptions
	{
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06001A7F RID: 6783
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06001A80 RID: 6784
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06001A81 RID: 6785
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06001A82 RID: 6786
		// (set) Token: 0x06001A83 RID: 6787
		[DispId(100)]
		WdFootnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06001A84 RID: 6788
		// (set) Token: 0x06001A85 RID: 6789
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06001A86 RID: 6790
		// (set) Token: 0x06001A87 RID: 6791
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06001A88 RID: 6792
		// (set) Token: 0x06001A89 RID: 6793
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
