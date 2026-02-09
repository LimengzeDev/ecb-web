using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000167 RID: 359
	[Guid("0002086C-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISeriesCollection : IEnumerable
	{
		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06001929 RID: 6441
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x0600192A RID: 6442
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x0600192B RID: 6443
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600192C RID: 6444
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series Add([MarshalAs(UnmanagedType.Struct)] [In] object Source, [In] XlRowCol Rowcol = XlRowCol.xlColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x0600192D RID: 6445
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600192E RID: 6446
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Extend([MarshalAs(UnmanagedType.Struct)] [In] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels);

		// Token: 0x0600192F RID: 6447
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001930 RID: 6448
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001931 RID: 6449
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste([In] XlRowCol Rowcol = XlRowCol.xlColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewSeries);

		// Token: 0x06001932 RID: 6450
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series NewSeries();
	}
}
