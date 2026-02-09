using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000139 RID: 313
	[Guid("000C03BF-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface GradientStop : _IMsoDispObj
	{
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000A8C RID: 2700
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000A8D RID: 2701
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000A8E RID: 2702
		[DispId(1)]
		ColorFormat Color { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000A8F RID: 2703
		// (set) Token: 0x06000A90 RID: 2704
		[DispId(2)]
		float Position { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000A91 RID: 2705
		// (set) Token: 0x06000A92 RID: 2706
		[DispId(3)]
		float Transparency { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
