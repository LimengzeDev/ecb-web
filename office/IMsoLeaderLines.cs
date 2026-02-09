using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A3 RID: 419
	[TypeLibType(4304)]
	[Guid("000C1723-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoLeaderLines
	{
		// Token: 0x06000CF0 RID: 3312
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06000CF1 RID: 3313
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000CF2 RID: 3314
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06000CF3 RID: 3315
		[DispId(1610743811)]
		IMsoChartFormat Format { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06000CF4 RID: 3316
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06000CF5 RID: 3317
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06000CF6 RID: 3318
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
