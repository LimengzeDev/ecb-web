using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010C RID: 268
	[TypeLibType(4288)]
	[Guid("00020929-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FormFields : IEnumerable
	{
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060009AE RID: 2478
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060009AF RID: 2479
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060009B0 RID: 2480
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060009B1 RID: 2481
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060009B2 RID: 2482
		// (set) Token: 0x060009B3 RID: 2483
		[DispId(2)]
		bool Shaded { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009B4 RID: 2484
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000538 RID: 1336
		[DispId(0)]
		FormField this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060009B6 RID: 2486
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FormField Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] WdFieldType Type);
	}
}
