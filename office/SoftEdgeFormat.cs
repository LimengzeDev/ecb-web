using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200013D RID: 317
	[Guid("000C03BC-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SoftEdgeFormat : _IMsoDispObj
	{
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000A9B RID: 2715
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000A9C RID: 2716
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000A9D RID: 2717
		// (set) Token: 0x06000A9E RID: 2718
		[DispId(1)]
		MsoSoftEdgeType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000A9F RID: 2719
		// (set) Token: 0x06000AA0 RID: 2720
		[DispId(2)]
		float Radius { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
