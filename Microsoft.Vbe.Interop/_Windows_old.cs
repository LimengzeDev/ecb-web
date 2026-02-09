using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000008 RID: 8
	[DefaultMember("Item")]
	[Guid("0002E16A-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[ComImport]
	public interface _Windows_old : IEnumerable
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000028 RID: 40
		[DispId(1)]
		VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000029 RID: 41
		[DispId(2)]
		Application Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600002A RID: 42
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600002B RID: 43
		[DispId(201)]
		int Count { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600002C RID: 44
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
