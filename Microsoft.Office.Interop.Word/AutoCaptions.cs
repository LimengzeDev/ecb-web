using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000130 RID: 304
	[TypeLibType(4288)]
	[Guid("0002097A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AutoCaptions : IEnumerable
	{
		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06000CD4 RID: 3284
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06000CD5 RID: 3285
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06000CD6 RID: 3286
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000CD7 RID: 3287
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06000CD8 RID: 3288
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D8 RID: 1752
		[DispId(0)]
		AutoCaption this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000CDA RID: 3290
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAutoInsert();
	}
}
