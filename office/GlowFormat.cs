using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200013E RID: 318
	[Guid("000C03BD-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface GlowFormat : _IMsoDispObj
	{
		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000AA1 RID: 2721
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000AA2 RID: 2722
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000AA3 RID: 2723
		// (set) Token: 0x06000AA4 RID: 2724
		[DispId(1)]
		float Radius { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000AA5 RID: 2725
		[DispId(2)]
		ColorFormat Color { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000AA6 RID: 2726
		// (set) Token: 0x06000AA7 RID: 2727
		[DispId(3)]
		float Transparency { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
