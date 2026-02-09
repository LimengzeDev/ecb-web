using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200013F RID: 319
	[Guid("000C03BE-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReflectionFormat : _IMsoDispObj
	{
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000AA8 RID: 2728
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000AA9 RID: 2729
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000AAA RID: 2730
		// (set) Token: 0x06000AAB RID: 2731
		[DispId(1)]
		MsoReflectionType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000AAC RID: 2732
		// (set) Token: 0x06000AAD RID: 2733
		[DispId(2)]
		float Transparency { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000AAE RID: 2734
		// (set) Token: 0x06000AAF RID: 2735
		[DispId(3)]
		float Size { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000AB0 RID: 2736
		// (set) Token: 0x06000AB1 RID: 2737
		[DispId(4)]
		float Offset { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000AB2 RID: 2738
		// (set) Token: 0x06000AB3 RID: 2739
		[DispId(5)]
		float Blur { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
