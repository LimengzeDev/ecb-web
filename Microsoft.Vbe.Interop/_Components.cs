using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000031 RID: 49
	[DefaultMember("Item")]
	[Guid("0002E161-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[ComImport]
	public interface _Components : IEnumerable
	{
		// Token: 0x060000CC RID: 204
		[DispId(0)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Component Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000CD RID: 205
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000CE RID: 206
		[DispId(2)]
		VBProject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000CF RID: 207
		[DispId(10)]
		int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000D0 RID: 208
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060000D1 RID: 209
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Interface)] [In] Component Component);

		// Token: 0x060000D2 RID: 210
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Component Add([In] vbext_ComponentType ComponentType);

		// Token: 0x060000D3 RID: 211
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Component Import([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000D4 RID: 212
		[DispId(20)]
		VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
