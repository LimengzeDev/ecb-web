using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B2 RID: 434
	[TypeLibType(4112)]
	[Guid("000C1722-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Trendlines : IEnumerable
	{
		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06000E37 RID: 3639
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E38 RID: 3640
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoTrendline Add([In] XlTrendlineType Type = XlTrendlineType.xlLinear, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Order, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Period, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Backward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Intercept, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayEquation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayRSquared, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06000E39 RID: 3641
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E3A RID: 3642
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoTrendline Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000E3B RID: 3643
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06000E3C RID: 3644
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06000E3D RID: 3645
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C8 RID: 1992
		[DispId(0)]
		[IndexerName("_Default")]
		IMsoTrendline this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
