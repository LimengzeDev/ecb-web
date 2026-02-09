using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000034 RID: 52
	[Guid("0002E162-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[DefaultMember("Item")]
	[ComImport]
	public interface _VBComponents_Old : IEnumerable
	{
		// Token: 0x060000DF RID: 223
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000E0 RID: 224
		[DispId(2)]
		VBProject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000E1 RID: 225
		[DispId(10)]
		int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000E2 RID: 226
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060000E3 RID: 227
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);

		// Token: 0x060000E4 RID: 228
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent Add([In] vbext_ComponentType ComponentType);

		// Token: 0x060000E5 RID: 229
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent Import([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000E6 RID: 230
		[DispId(20)]
		VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
