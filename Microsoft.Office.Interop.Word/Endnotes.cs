using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F6 RID: 246
	[Guid("00020941-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Endnotes : IEnumerable
	{
		// Token: 0x0600081E RID: 2078
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600081F RID: 2079
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000820 RID: 2080
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000821 RID: 2081
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000822 RID: 2082
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000823 RID: 2083
		// (set) Token: 0x06000824 RID: 2084
		[DispId(100)]
		WdEndnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000825 RID: 2085
		// (set) Token: 0x06000826 RID: 2086
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000827 RID: 2087
		// (set) Token: 0x06000828 RID: 2088
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000829 RID: 2089
		// (set) Token: 0x0600082A RID: 2090
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600082B RID: 2091
		[DispId(104)]
		Range Separator { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600082C RID: 2092
		[DispId(105)]
		Range ContinuationSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600082D RID: 2093
		[DispId(106)]
		Range ContinuationNotice { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000450 RID: 1104
		[DispId(0)]
		Endnote this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600082F RID: 2095
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Endnote Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text);

		// Token: 0x06000830 RID: 2096
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert();

		// Token: 0x06000831 RID: 2097
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapWithFootnotes();

		// Token: 0x06000832 RID: 2098
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetSeparator();

		// Token: 0x06000833 RID: 2099
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationSeparator();

		// Token: 0x06000834 RID: 2100
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationNotice();
	}
}
