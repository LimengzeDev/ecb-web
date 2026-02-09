using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200002F RID: 47
	[TypeLibType(4176)]
	[Guid("BE39F3D4-1B13-11D0-887F-00A0C90F2744")]
	[DefaultMember("Item")]
	[ComImport]
	public interface SelectedComponents : IEnumerable
	{
		// Token: 0x060000C7 RID: 199
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Component Item([In] int index);

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000C8 RID: 200
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000C9 RID: 201
		[DispId(2)]
		VBProject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000CA RID: 202
		[DispId(10)]
		int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000CB RID: 203
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
