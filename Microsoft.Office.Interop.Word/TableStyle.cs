using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022D RID: 557
	[TypeLibType(4288)]
	[Guid("B7564E97-0519-4C68-B400-3803E7C63242")]
	[ComImport]
	public interface TableStyle
	{
		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06001A4E RID: 6734
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06001A4F RID: 6735
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06001A50 RID: 6736
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06001A51 RID: 6737
		// (set) Token: 0x06001A52 RID: 6738
		[DispId(2)]
		bool AllowPageBreaks { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06001A53 RID: 6739
		// (set) Token: 0x06001A54 RID: 6740
		[DispId(3)]
		Borders Borders { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06001A55 RID: 6741
		// (set) Token: 0x06001A56 RID: 6742
		[DispId(4)]
		float BottomPadding { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06001A57 RID: 6743
		// (set) Token: 0x06001A58 RID: 6744
		[DispId(5)]
		float LeftPadding { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06001A59 RID: 6745
		// (set) Token: 0x06001A5A RID: 6746
		[DispId(6)]
		float TopPadding { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06001A5B RID: 6747
		// (set) Token: 0x06001A5C RID: 6748
		[DispId(7)]
		float RightPadding { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06001A5D RID: 6749
		// (set) Token: 0x06001A5E RID: 6750
		[DispId(9)]
		WdRowAlignment Alignment { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06001A5F RID: 6751
		// (set) Token: 0x06001A60 RID: 6752
		[DispId(10)]
		float Spacing { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001A61 RID: 6753
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ConditionalStyle Condition([In] WdConditionCode ConditionCode);

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06001A62 RID: 6754
		// (set) Token: 0x06001A63 RID: 6755
		[DispId(12)]
		WdTableDirection TableDirection { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06001A64 RID: 6756
		// (set) Token: 0x06001A65 RID: 6757
		[DispId(13)]
		int AllowBreakAcrossPage { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06001A66 RID: 6758
		// (set) Token: 0x06001A67 RID: 6759
		[DispId(14)]
		float LeftIndent { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06001A68 RID: 6760
		[DispId(15)]
		Shading Shading { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06001A69 RID: 6761
		// (set) Token: 0x06001A6A RID: 6762
		[DispId(17)]
		int RowStripe { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06001A6B RID: 6763
		// (set) Token: 0x06001A6C RID: 6764
		[DispId(18)]
		int ColumnStripe { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
