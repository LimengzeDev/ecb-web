using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000133 RID: 307
	[TypeLibType(4288)]
	[Guid("0002097D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Index
	{
		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06000CF1 RID: 3313
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06000CF2 RID: 3314
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06000CF3 RID: 3315
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06000CF4 RID: 3316
		// (set) Token: 0x06000CF5 RID: 3317
		[DispId(1)]
		WdHeadingSeparator HeadingSeparator { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06000CF6 RID: 3318
		// (set) Token: 0x06000CF7 RID: 3319
		[DispId(2)]
		bool RightAlignPageNumbers { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06000CF8 RID: 3320
		// (set) Token: 0x06000CF9 RID: 3321
		[DispId(3)]
		WdIndexType Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06000CFA RID: 3322
		// (set) Token: 0x06000CFB RID: 3323
		[DispId(4)]
		int NumberOfColumns { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06000CFC RID: 3324
		[DispId(5)]
		Range Range { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06000CFD RID: 3325
		// (set) Token: 0x06000CFE RID: 3326
		[DispId(6)]
		WdTabLeader TabLeader { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06000CFF RID: 3327
		// (set) Token: 0x06000D00 RID: 3328
		[DispId(7)]
		bool AccentedLetters { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06000D01 RID: 3329
		// (set) Token: 0x06000D02 RID: 3330
		[DispId(8)]
		WdIndexSortBy SortBy { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06000D03 RID: 3331
		// (set) Token: 0x06000D04 RID: 3332
		[DispId(9)]
		WdIndexFilter Filter { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D05 RID: 3333
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000D06 RID: 3334
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06000D07 RID: 3335
		// (set) Token: 0x06000D08 RID: 3336
		[DispId(10)]
		WdLanguageID IndexLanguage { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
