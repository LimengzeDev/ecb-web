using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A9 RID: 425
	[TypeLibType(4112)]
	[Guid("000C1719-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LegendEntries : IEnumerable
	{
		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06000D3B RID: 3387
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06000D3C RID: 3388
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D3D RID: 3389
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LegendEntry Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000D3E RID: 3390
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06000D3F RID: 3391
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06000D40 RID: 3392
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073A RID: 1850
		[DispId(0)]
		[IndexerName("_Default")]
		LegendEntry this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
