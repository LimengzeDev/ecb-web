using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200002D RID: 45
	[DefaultMember("Item")]
	[ClassInterface(0)]
	[Guid("0002E101-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComImport]
	public class VBProjectsClass : _VBProjects, VBProjects
	{
		// Token: 0x060000BE RID: 190
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern VBProjectsClass();

		// Token: 0x060000BF RID: 191
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBProject Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000C0 RID: 192
		[DispId(20)]
		public virtual extern VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000C1 RID: 193
		[DispId(2)]
		public virtual extern VBE Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000C2 RID: 194
		[DispId(10)]
		public virtual extern int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000C3 RID: 195
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x060000C4 RID: 196
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBProject Add([In] vbext_ProjectType Type);

		// Token: 0x060000C5 RID: 197
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove([MarshalAs(UnmanagedType.Interface)] [In] VBProject lpc);

		// Token: 0x060000C6 RID: 198
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBProject Open([MarshalAs(UnmanagedType.BStr)] [In] string bstrPath);
	}
}
