using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000139 RID: 313
	[TypeLibType(4288)]
	[Guid("00020983-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Tasks : IEnumerable
	{
		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06000D45 RID: 3397
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06000D46 RID: 3398
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06000D47 RID: 3399
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000D48 RID: 3400
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06000D49 RID: 3401
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071E RID: 1822
		[DispId(0)]
		Task this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000D4B RID: 3403
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Exists([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000D4C RID: 3404
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExitWindows();
	}
}
