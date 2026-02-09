using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000009 RID: 9
	[Guid("F57B7ED0-D8AB-11D1-85DF-00C04F98F42C")]
	[DefaultMember("Item")]
	[TypeLibType(4160)]
	[ComImport]
	public interface _Windows : _Windows_old
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600002D RID: 45
		[DispId(1)]
		VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600002E RID: 46
		[DispId(2)]
		Application Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600002F RID: 47
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000030 RID: 48
		[DispId(201)]
		int Count { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000031 RID: 49
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000032 RID: 50
		[DispId(300)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window CreateToolWindow([MarshalAs(UnmanagedType.Interface)] [In] AddIn AddInInst, [MarshalAs(UnmanagedType.BStr)] [In] string ProgId, [MarshalAs(UnmanagedType.BStr)] [In] string Caption, [MarshalAs(UnmanagedType.BStr)] [In] string GuidPosition, [MarshalAs(UnmanagedType.IDispatch)] [In] [Out] ref object DocObj);
	}
}
