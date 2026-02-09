using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000040 RID: 64
	[TypeLibType(4160)]
	[DefaultMember("Item")]
	[Guid("0002E188-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Properties : IEnumerable
	{
		// Token: 0x0600013F RID: 319
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Property Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000140 RID: 320
		[DispId(1)]
		Application Application { [DispId(1)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000141 RID: 321
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000142 RID: 322
		[DispId(40)]
		int Count { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000143 RID: 323
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000144 RID: 324
		[DispId(10)]
		VBE VBE { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
