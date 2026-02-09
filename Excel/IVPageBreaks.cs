using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E2 RID: 226
	[Guid("00024405-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IVPageBreaks : IEnumerable
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600058C RID: 1420
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600058D RID: 1421
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x0600058E RID: 1422
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600058F RID: 1423
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000590 RID: 1424
		[DispId(170)]
		VPageBreak Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700025E RID: 606
		[DispId(0)]
		[IndexerName("_Default")]
		VPageBreak this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000592 RID: 1426
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000593 RID: 1427
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VPageBreak Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Before);
	}
}
