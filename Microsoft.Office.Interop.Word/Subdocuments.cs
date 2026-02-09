using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013E RID: 318
	[Guid("00020988-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Subdocuments : IEnumerable
	{
		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06000D80 RID: 3456
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06000D81 RID: 3457
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06000D82 RID: 3458
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06000D83 RID: 3459
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D84 RID: 3460
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06000D85 RID: 3461
		// (set) Token: 0x06000D86 RID: 3462
		[DispId(2)]
		bool Expanded { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000745 RID: 1861
		[DispId(0)]
		Subdocument this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000D88 RID: 3464
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Subdocument AddFromFile([MarshalAs(UnmanagedType.Struct)] [In] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate);

		// Token: 0x06000D89 RID: 3465
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Subdocument AddFromRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000D8A RID: 3466
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FirstSubdocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LastSubdocument);

		// Token: 0x06000D8B RID: 3467
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000D8C RID: 3468
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();
	}
}
