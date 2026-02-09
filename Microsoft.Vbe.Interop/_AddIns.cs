using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000043 RID: 67
	[TypeLibType(4160)]
	[Guid("DA936B62-AC8B-11D1-B6E5-00A0C90F2744")]
	[DefaultMember("Item")]
	[ComImport]
	public interface _AddIns : IEnumerable
	{
		// Token: 0x0600014C RID: 332
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AddIn Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600014D RID: 333
		[DispId(1)]
		VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600014E RID: 334
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600014F RID: 335
		[DispId(40)]
		int Count { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000150 RID: 336
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000151 RID: 337
		[DispId(41)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();
	}
}
