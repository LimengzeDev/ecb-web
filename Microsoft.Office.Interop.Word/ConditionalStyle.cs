using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022E RID: 558
	[Guid("1498F56D-ED33-41F9-B37B-EF30E50B08AC")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ConditionalStyle
	{
		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06001A6D RID: 6765
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06001A6E RID: 6766
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06001A6F RID: 6767
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06001A70 RID: 6768
		[DispId(1)]
		Shading Shading { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06001A71 RID: 6769
		// (set) Token: 0x06001A72 RID: 6770
		[DispId(2)]
		Borders Borders { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06001A73 RID: 6771
		// (set) Token: 0x06001A74 RID: 6772
		[DispId(3)]
		float BottomPadding { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06001A75 RID: 6773
		// (set) Token: 0x06001A76 RID: 6774
		[DispId(4)]
		float TopPadding { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06001A77 RID: 6775
		// (set) Token: 0x06001A78 RID: 6776
		[DispId(5)]
		float LeftPadding { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06001A79 RID: 6777
		// (set) Token: 0x06001A7A RID: 6778
		[DispId(6)]
		float RightPadding { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06001A7B RID: 6779
		// (set) Token: 0x06001A7C RID: 6780
		[DispId(9)]
		ParagraphFormat ParagraphFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06001A7D RID: 6781
		// (set) Token: 0x06001A7E RID: 6782
		[DispId(10)]
		Font Font { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
