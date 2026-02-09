using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001AE RID: 430
	[Guid("000C170A-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface SeriesCollection : IEnumerable
	{
		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06000D9F RID: 3487
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000DA0 RID: 3488
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoSeries Add([MarshalAs(UnmanagedType.Struct)] [In] object Source, [In] XlRowCol Rowcol = XlRowCol.xlColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06000DA1 RID: 3489
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000DA2 RID: 3490
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Extend([MarshalAs(UnmanagedType.Struct)] [In] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels);

		// Token: 0x06000DA3 RID: 3491
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoSeries Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000DA4 RID: 3492
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000DA5 RID: 3493
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste([In] XlRowCol Rowcol = XlRowCol.xlColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewSeries);

		// Token: 0x06000DA6 RID: 3494
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoSeries NewSeries();

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06000DA7 RID: 3495
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06000DA8 RID: 3496
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700077A RID: 1914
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
