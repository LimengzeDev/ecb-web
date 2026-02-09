using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000206 RID: 518
	[Guid("000C1732-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface FullSeriesCollection : IEnumerable
	{
		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06001193 RID: 4499
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06001194 RID: 4500
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001195 RID: 4501
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoSeries Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001196 RID: 4502
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06001197 RID: 4503
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06001198 RID: 4504
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D0 RID: 2512
		[DispId(0)]
		[IndexerName("_Default")]
		IMsoSeries this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
