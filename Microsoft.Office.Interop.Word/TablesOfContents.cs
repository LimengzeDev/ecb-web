using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000121 RID: 289
	[TypeLibType(4288)]
	[Guid("00020914-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TablesOfContents : IEnumerable
	{
		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000B1E RID: 2846
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06000B1F RID: 2847
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06000B20 RID: 2848
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000B21 RID: 2849
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06000B22 RID: 2850
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06000B23 RID: 2851
		// (set) Token: 0x06000B24 RID: 2852
		[DispId(2)]
		WdTocFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700060B RID: 1547
		[DispId(0)]
		TableOfContents this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000B26 RID: 2854
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfContents AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles);

		// Token: 0x06000B27 RID: 2855
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000B28 RID: 2856
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfContents Add2000([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HidePageNumbersInWeb);

		// Token: 0x06000B29 RID: 2857
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfContents Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HidePageNumbersInWeb, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseOutlineLevels);
	}
}
