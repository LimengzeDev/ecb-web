using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E3 RID: 227
	[Guid("00024407-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IRecentFile
	{
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000594 RID: 1428
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000595 RID: 1429
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000596 RID: 1430
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000597 RID: 1431
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000598 RID: 1432
		[DispId(291)]
		string Path { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000599 RID: 1433
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600059A RID: 1434
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook Open();

		// Token: 0x0600059B RID: 1435
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
