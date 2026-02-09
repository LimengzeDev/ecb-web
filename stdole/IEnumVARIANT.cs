using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000007 RID: 7
	[Guid("00020404-0000-0000-C000-000000000046")]
	[InterfaceType(1)]
	[TypeLibType(16)]
	[ComImport]
	public interface IEnumVARIANT
	{
		// Token: 0x06000001 RID: 1
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Next([In] uint celt, [MarshalAs(UnmanagedType.Struct)] [In] ref object rgvar, out uint pceltFetched);

		// Token: 0x06000002 RID: 2
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Skip([In] uint celt);

		// Token: 0x06000003 RID: 3
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000004 RID: 4
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clone([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)] out IEnumerator ppenum);
	}
}
