using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000036 RID: 54
	[Guid("BE39F3D7-1B13-11D0-887F-00A0C90F2744")]
	[DefaultMember("Item")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class VBComponentsClass : _VBComponents, VBComponents
	{
		// Token: 0x060000F1 RID: 241
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern VBComponentsClass();

		// Token: 0x060000F2 RID: 242
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBComponent Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000F3 RID: 243
		[DispId(2)]
		public virtual extern VBProject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000F4 RID: 244
		[DispId(10)]
		public virtual extern int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000F5 RID: 245
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x060000F6 RID: 246
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);

		// Token: 0x060000F7 RID: 247
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBComponent Add([In] vbext_ComponentType ComponentType);

		// Token: 0x060000F8 RID: 248
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBComponent Import([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000F9 RID: 249
		[DispId(20)]
		public virtual extern VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000FA RID: 250
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBComponent AddCustom([MarshalAs(UnmanagedType.BStr)] [In] string ProgId);

		// Token: 0x060000FB RID: 251
		[TypeLibFunc(64)]
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern VBComponent AddMTDesigner([In] int index = 0);
	}
}
