using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A7 RID: 423
	[Guid("000C171B-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoInterior
	{
		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06000D14 RID: 3348
		// (set) Token: 0x06000D13 RID: 3347
		[DispId(1610743808)]
		object Color { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06000D16 RID: 3350
		// (set) Token: 0x06000D15 RID: 3349
		[DispId(1610743810)]
		object ColorIndex { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06000D18 RID: 3352
		// (set) Token: 0x06000D17 RID: 3351
		[DispId(1610743812)]
		object InvertIfNegative { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06000D1A RID: 3354
		// (set) Token: 0x06000D19 RID: 3353
		[DispId(1610743814)]
		object Pattern { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06000D1C RID: 3356
		// (set) Token: 0x06000D1B RID: 3355
		[DispId(1610743816)]
		object PatternColor { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06000D1E RID: 3358
		// (set) Token: 0x06000D1D RID: 3357
		[DispId(1610743818)]
		object PatternColorIndex { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06000D1F RID: 3359
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06000D20 RID: 3360
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06000D21 RID: 3361
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
