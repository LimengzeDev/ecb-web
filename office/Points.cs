using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B5 RID: 437
	[TypeLibType(4112)]
	[Guid("000C170D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Points : IEnumerable
	{
		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06000EC2 RID: 3778
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06000EC3 RID: 3779
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EC4 RID: 3780
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ChartPoint Item([In] int Index);

		// Token: 0x06000EC5 RID: 3781
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06000EC6 RID: 3782
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06000EC7 RID: 3783
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000817 RID: 2071
		[DispId(0)]
		[IndexerName("_Default")]
		ChartPoint this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
