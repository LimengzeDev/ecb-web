using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001AA RID: 426
	[TypeLibType(4304)]
	[Guid("000C1718-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ChartFont
	{
		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06000D43 RID: 3395
		// (set) Token: 0x06000D42 RID: 3394
		[DispId(1610743808)]
		object Background { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06000D45 RID: 3397
		// (set) Token: 0x06000D44 RID: 3396
		[DispId(1610743810)]
		object Bold { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06000D47 RID: 3399
		// (set) Token: 0x06000D46 RID: 3398
		[DispId(1610743812)]
		object Color { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06000D49 RID: 3401
		// (set) Token: 0x06000D48 RID: 3400
		[DispId(1610743814)]
		object ColorIndex { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06000D4B RID: 3403
		// (set) Token: 0x06000D4A RID: 3402
		[DispId(1610743816)]
		object FontStyle { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06000D4D RID: 3405
		// (set) Token: 0x06000D4C RID: 3404
		[DispId(1610743818)]
		object Italic { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06000D4F RID: 3407
		// (set) Token: 0x06000D4E RID: 3406
		[DispId(1610743820)]
		object Name { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06000D51 RID: 3409
		// (set) Token: 0x06000D50 RID: 3408
		[DispId(1610743822)]
		object OutlineFont { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06000D53 RID: 3411
		// (set) Token: 0x06000D52 RID: 3410
		[DispId(1610743824)]
		object Shadow { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06000D55 RID: 3413
		// (set) Token: 0x06000D54 RID: 3412
		[DispId(1610743826)]
		object Size { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06000D57 RID: 3415
		// (set) Token: 0x06000D56 RID: 3414
		[DispId(1610743828)]
		object StrikeThrough { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06000D59 RID: 3417
		// (set) Token: 0x06000D58 RID: 3416
		[DispId(1610743830)]
		object Subscript { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06000D5B RID: 3419
		// (set) Token: 0x06000D5A RID: 3418
		[DispId(1610743832)]
		object Superscript { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06000D5D RID: 3421
		// (set) Token: 0x06000D5C RID: 3420
		[DispId(1610743834)]
		object Underline { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06000D5E RID: 3422
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06000D5F RID: 3423
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06000D60 RID: 3424
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
