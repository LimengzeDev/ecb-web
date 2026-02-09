using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E4 RID: 228
	[TypeLibType(4112)]
	[Guid("00024406-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IRecentFiles : IEnumerable
	{
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600059C RID: 1436
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600059D RID: 1437
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600059E RID: 1438
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600059F RID: 1439
		// (set) Token: 0x060005A0 RID: 1440
		[DispId(1423)]
		int Maximum { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060005A1 RID: 1441
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060005A2 RID: 1442
		[DispId(170)]
		RecentFile Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700026B RID: 619
		[DispId(0)]
		[IndexerName("_Default")]
		RecentFile this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060005A4 RID: 1444
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RecentFile Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060005A5 RID: 1445
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
