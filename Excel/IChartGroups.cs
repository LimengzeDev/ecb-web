using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000162 RID: 354
	[TypeLibType(4112)]
	[Guid("0002085A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartGroups : IEnumerable
	{
		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06001895 RID: 6293
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06001896 RID: 6294
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06001897 RID: 6295
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06001898 RID: 6296
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001899 RID: 6297
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ChartGroup Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600189A RID: 6298
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
