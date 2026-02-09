using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CD RID: 205
	[TypeLibType(4288)]
	[Guid("00020967-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Bookmarks : IEnumerable
	{
		// Token: 0x060002EF RID: 751
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060002F0 RID: 752
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060002F1 RID: 753
		// (set) Token: 0x060002F2 RID: 754
		[DispId(3)]
		WdBookmarkSortBy DefaultSorting { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060002F3 RID: 755
		// (set) Token: 0x060002F4 RID: 756
		[DispId(4)]
		bool ShowHidden { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060002F5 RID: 757
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060002F6 RID: 758
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060002F7 RID: 759
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000198 RID: 408
		[DispId(0)]
		Bookmark this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060002F9 RID: 761
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Bookmark Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x060002FA RID: 762
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Exists([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
