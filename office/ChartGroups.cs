using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001C2 RID: 450
	[TypeLibType(4304)]
	[Guid("000C172B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ChartGroups : IEnumerable
	{
		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06001059 RID: 4185
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x0600105A RID: 4186
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600105B RID: 4187
		[DispId(170)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoChartGroup Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600105C RID: 4188
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x0600105D RID: 4189
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x0600105E RID: 4190
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
