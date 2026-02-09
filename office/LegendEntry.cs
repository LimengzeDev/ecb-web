using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001AC RID: 428
	[Guid("000C171A-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface LegendEntry
	{
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06000D6A RID: 3434
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000D6B RID: 3435
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000D6C RID: 3436
		[DispId(146)]
		ChartFont Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06000D6D RID: 3437
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06000D6E RID: 3438
		[DispId(174)]
		IMsoLegendKey LegendKey { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000D6F RID: 3439
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06000D70 RID: 3440
		// (set) Token: 0x06000D71 RID: 3441
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06000D72 RID: 3442
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06000D73 RID: 3443
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06000D74 RID: 3444
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06000D75 RID: 3445
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06000D76 RID: 3446
		[DispId(1610743820)]
		IMsoChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06000D77 RID: 3447
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06000D78 RID: 3448
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
