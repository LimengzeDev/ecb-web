using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F5 RID: 245
	[Guid("00020942-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Footnotes : IEnumerable
	{
		// Token: 0x06000807 RID: 2055
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000808 RID: 2056
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000809 RID: 2057
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x0600080A RID: 2058
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x0600080B RID: 2059
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x0600080C RID: 2060
		// (set) Token: 0x0600080D RID: 2061
		[DispId(100)]
		WdFootnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x0600080E RID: 2062
		// (set) Token: 0x0600080F RID: 2063
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000810 RID: 2064
		// (set) Token: 0x06000811 RID: 2065
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000812 RID: 2066
		// (set) Token: 0x06000813 RID: 2067
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000814 RID: 2068
		[DispId(104)]
		Range Separator { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000815 RID: 2069
		[DispId(105)]
		Range ContinuationSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000816 RID: 2070
		[DispId(106)]
		Range ContinuationNotice { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000444 RID: 1092
		[DispId(0)]
		Footnote this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000818 RID: 2072
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Footnote Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text);

		// Token: 0x06000819 RID: 2073
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert();

		// Token: 0x0600081A RID: 2074
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapWithEndnotes();

		// Token: 0x0600081B RID: 2075
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetSeparator();

		// Token: 0x0600081C RID: 2076
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationSeparator();

		// Token: 0x0600081D RID: 2077
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationNotice();
	}
}
