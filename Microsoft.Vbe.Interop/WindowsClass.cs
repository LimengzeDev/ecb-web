using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200000A RID: 10
	[Guid("0002E185-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class WindowsClass : _Windows, Windows
	{
		// Token: 0x06000033 RID: 51
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern WindowsClass();

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000034 RID: 52
		[DispId(1)]
		public virtual extern VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000035 RID: 53
		[DispId(2)]
		public virtual extern Application Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000036 RID: 54
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000037 RID: 55
		[DispId(201)]
		public virtual extern int Count { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000038 RID: 56
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x06000039 RID: 57
		[DispId(300)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window CreateToolWindow([MarshalAs(UnmanagedType.Interface)] [In] AddIn AddInInst, [MarshalAs(UnmanagedType.BStr)] [In] string ProgId, [MarshalAs(UnmanagedType.BStr)] [In] string Caption, [MarshalAs(UnmanagedType.BStr)] [In] string GuidPosition, [MarshalAs(UnmanagedType.IDispatch)] [In] [Out] ref object DocObj);
	}
}
