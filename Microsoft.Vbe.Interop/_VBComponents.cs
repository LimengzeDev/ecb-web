using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000035 RID: 53
	[TypeLibType(4160)]
	[DefaultMember("Item")]
	[Guid("EEE0091C-E393-11D1-BB03-00C04FB6C4A6")]
	[ComImport]
	public interface _VBComponents : _VBComponents_Old
	{
		// Token: 0x060000E7 RID: 231
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000E8 RID: 232
		[DispId(2)]
		VBProject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000E9 RID: 233
		[DispId(10)]
		int Count { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000EA RID: 234
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060000EB RID: 235
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);

		// Token: 0x060000EC RID: 236
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent Add([In] vbext_ComponentType ComponentType);

		// Token: 0x060000ED RID: 237
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent Import([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000EE RID: 238
		[DispId(20)]
		VBE VBE { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000EF RID: 239
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent AddCustom([MarshalAs(UnmanagedType.BStr)] [In] string ProgId);

		// Token: 0x060000F0 RID: 240
		[TypeLibFunc(64)]
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VBComponent AddMTDesigner([In] int index = 0);
	}
}
