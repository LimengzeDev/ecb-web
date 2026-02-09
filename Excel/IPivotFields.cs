using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000104 RID: 260
	[TypeLibType(4112)]
	[Guid("00020875-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotFields : IEnumerable
	{
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000A31 RID: 2609
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000A32 RID: 2610
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000A33 RID: 2611
		[DispId(150)]
		PivotTable Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000A34 RID: 2612
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A35 RID: 2613
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000A36 RID: 2614
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
