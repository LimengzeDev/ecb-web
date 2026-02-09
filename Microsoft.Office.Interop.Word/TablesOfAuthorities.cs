using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000123 RID: 291
	[Guid("00020912-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TablesOfAuthorities : IEnumerable
	{
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06000B46 RID: 2886
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06000B47 RID: 2887
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06000B48 RID: 2888
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000B49 RID: 2889
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06000B4A RID: 2890
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06000B4B RID: 2891
		// (set) Token: 0x06000B4C RID: 2892
		[DispId(2)]
		WdToaFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000620 RID: 1568
		[DispId(0)]
		TableOfAuthorities this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000B4E RID: 2894
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfAuthorities Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bookmark, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Passim, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeepEntryFormatting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeSequenceName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntrySeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageRangeSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeCategoryHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageNumberSeparator);

		// Token: 0x06000B4F RID: 2895
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextCitation([MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation);

		// Token: 0x06000B50 RID: 2896
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkCitation([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitationAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category);

		// Token: 0x06000B51 RID: 2897
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MarkAllCitations([MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitationAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category);
	}
}
