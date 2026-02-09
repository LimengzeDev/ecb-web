using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000FE RID: 254
	[TypeLibType(4112)]
	[Guid("0002441D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotCaches : IEnumerable
	{
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000925 RID: 2341
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000926 RID: 2342
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000927 RID: 2343
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000928 RID: 2344
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000929 RID: 2345
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000439 RID: 1081
		[DispId(0)]
		[IndexerName("_Default")]
		PivotCache this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600092B RID: 2347
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600092C RID: 2348
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Add([In] XlPivotTableSourceType SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData);
	}
}
