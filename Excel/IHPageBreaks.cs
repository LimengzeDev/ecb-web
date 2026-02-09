using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E1 RID: 225
	[TypeLibType(4112)]
	[Guid("00024404-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IHPageBreaks : IEnumerable
	{
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000584 RID: 1412
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000585 RID: 1413
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000586 RID: 1414
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000587 RID: 1415
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000588 RID: 1416
		[DispId(170)]
		HPageBreak Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000258 RID: 600
		[DispId(0)]
		[IndexerName("_Default")]
		HPageBreak this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600058A RID: 1418
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600058B RID: 1419
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HPageBreak Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Before);
	}
}
