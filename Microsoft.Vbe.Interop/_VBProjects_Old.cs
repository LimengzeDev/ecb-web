using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200002B RID: 43
	[TypeLibType(4176)]
	[DefaultMember("Item")]
	[Guid("0002E165-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _VBProjects_Old : IEnumerable
	{
		// Token: 0x060000B1 RID: 177
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBProject Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000B2 RID: 178
		[DispId(20)]
		VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000B3 RID: 179
		[DispId(2)]
		VBE Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000B4 RID: 180
		[DispId(10)]
		int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000B5 RID: 181
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
