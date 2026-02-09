using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B7 RID: 439
	[TypeLibType(4304)]
	[Guid("000C1712-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Axes
	{
		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06000F02 RID: 3842
		[DispId(1610743808)]
		int Count { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06000F03 RID: 3843
		[DispId(1610743809)]
		IMsoAxis Item { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06000F04 RID: 3844
		[DispId(1610743810)]
		object _NewEnum { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IUnknown)] get; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06000F05 RID: 3845
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06000F06 RID: 3846
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700083C RID: 2108
		[DispId(0)]
		[IndexerName("_Default")]
		IMsoAxis this[[In] XlAxisType Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06000F08 RID: 3848
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
