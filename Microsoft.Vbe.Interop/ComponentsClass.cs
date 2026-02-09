using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000032 RID: 50
	[DefaultMember("Item")]
	[Guid("BE39F3D6-1B13-11D0-887F-00A0C90F2744")]
	[TypeLibType(18)]
	[ClassInterface(0)]
	[ComImport]
	public class ComponentsClass : _Components, Components, IEnumerable
	{
		// Token: 0x060000D5 RID: 213
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ComponentsClass();

		// Token: 0x060000D6 RID: 214
		[DispId(0)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Component Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000D7 RID: 215
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000D8 RID: 216
		[DispId(2)]
		public virtual extern VBProject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000D9 RID: 217
		[DispId(10)]
		public virtual extern int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000DA RID: 218
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x060000DB RID: 219
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove([MarshalAs(UnmanagedType.Interface)] [In] Component Component);

		// Token: 0x060000DC RID: 220
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Component Add([In] vbext_ComponentType ComponentType);

		// Token: 0x060000DD RID: 221
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Component Import([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000DE RID: 222
		[DispId(20)]
		public virtual extern VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
