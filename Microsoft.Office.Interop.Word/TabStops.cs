using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E2 RID: 226
	[TypeLibType(4288)]
	[Guid("00020955-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TabStops : IEnumerable
	{
		// Token: 0x060005D8 RID: 1496
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060005D9 RID: 1497
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060005DA RID: 1498
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060005DB RID: 1499
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060005DC RID: 1500
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000310 RID: 784
		[DispId(0)]
		TabStop this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060005DE RID: 1502
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop Add([In] float Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Leader);

		// Token: 0x060005DF RID: 1503
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();

		// Token: 0x060005E0 RID: 1504
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop Before([In] float Position);

		// Token: 0x060005E1 RID: 1505
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop After([In] float Position);
	}
}
