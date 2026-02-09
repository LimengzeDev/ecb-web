using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000136 RID: 310
	[Guid("00020980-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Revisions : IEnumerable
	{
		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06000D1C RID: 3356
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06000D1D RID: 3357
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06000D1E RID: 3358
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000D1F RID: 3359
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06000D20 RID: 3360
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000705 RID: 1797
		[DispId(0)]
		Revision this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000D22 RID: 3362
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAll();

		// Token: 0x06000D23 RID: 3363
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAll();
	}
}
