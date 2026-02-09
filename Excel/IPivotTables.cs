using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000102 RID: 258
	[TypeLibType(4112)]
	[Guid("00020873-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotTables : IEnumerable
	{
		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060009C6 RID: 2502
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060009C7 RID: 2503
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060009C8 RID: 2504
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060009C9 RID: 2505
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060009CA RID: 2506
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060009CB RID: 2507
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060009CC RID: 2508
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable Add([MarshalAs(UnmanagedType.Interface)] [In] PivotCache PivotCache, [MarshalAs(UnmanagedType.Struct)] [In] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DefaultVersion);
	}
}
