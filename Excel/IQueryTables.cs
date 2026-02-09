using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200014E RID: 334
	[TypeLibType(4112)]
	[Guid("00024429-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IQueryTables : IEnumerable
	{
		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x0600170C RID: 5900
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x0600170D RID: 5901
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x0600170E RID: 5902
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x0600170F RID: 5903
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001710 RID: 5904
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryTable Add([MarshalAs(UnmanagedType.Struct)] [In] object Connection, [MarshalAs(UnmanagedType.Interface)] [In] Range Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sql);

		// Token: 0x06001711 RID: 5905
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryTable Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000AC5 RID: 2757
		[DispId(0)]
		[IndexerName("_Default")]
		QueryTable this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001713 RID: 5907
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
