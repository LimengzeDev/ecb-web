using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200002C RID: 44
	[Guid("EEE00919-E393-11D1-BB03-00C04FB6C4A6")]
	[TypeLibType(4160)]
	[DefaultMember("Item")]
	[ComImport]
	public interface _VBProjects : _VBProjects_Old
	{
		// Token: 0x060000B6 RID: 182
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBProject Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000B7 RID: 183
		[DispId(20)]
		VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000B8 RID: 184
		[DispId(2)]
		VBE Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000B9 RID: 185
		[DispId(10)]
		int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000BA RID: 186
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060000BB RID: 187
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBProject Add([In] vbext_ProjectType Type);

		// Token: 0x060000BC RID: 188
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Interface)] [In] VBProject lpc);

		// Token: 0x060000BD RID: 189
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBProject Open([MarshalAs(UnmanagedType.BStr)] [In] string bstrPath);
	}
}
