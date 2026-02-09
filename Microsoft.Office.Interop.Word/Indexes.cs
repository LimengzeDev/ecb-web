using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000132 RID: 306
	[Guid("0002097C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Indexes : IEnumerable
	{
		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06000CE4 RID: 3300
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06000CE5 RID: 3301
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06000CE6 RID: 3302
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000CE7 RID: 3303
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06000CE8 RID: 3304
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06000CE9 RID: 3305
		// (set) Token: 0x06000CEA RID: 3306
		[DispId(2)]
		WdIndexFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E5 RID: 1765
		[DispId(0)]
		Index this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000CEC RID: 3308
		[DispId(100)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Index AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeadingSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberOfColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AccentedLetters);

		// Token: 0x06000CED RID: 3309
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReferenceAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BookmarkName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bold, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Italic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reading);

		// Token: 0x06000CEE RID: 3310
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MarkAllEntries([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReferenceAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BookmarkName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bold, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Italic);

		// Token: 0x06000CEF RID: 3311
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoMarkEntries([MarshalAs(UnmanagedType.BStr)] [In] string ConcordanceFileName);

		// Token: 0x06000CF0 RID: 3312
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Index Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeadingSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberOfColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AccentedLetters, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IndexLanguage);
	}
}
