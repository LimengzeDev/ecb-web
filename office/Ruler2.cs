using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001CC RID: 460
	[TypeLibType(4288)]
	[Guid("000C03C1-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Ruler2 : _IMsoDispObj
	{
		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060010A1 RID: 4257
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060010A2 RID: 4258
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060010A3 RID: 4259
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060010A4 RID: 4260
		[DispId(2)]
		RulerLevels2 Levels { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060010A5 RID: 4261
		[DispId(3)]
		TabStops2 TabStops { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
