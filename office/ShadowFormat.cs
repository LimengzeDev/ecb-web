using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000061 RID: 97
	[Guid("000C031B-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ShadowFormat : _IMsoDispObj
	{
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000309 RID: 777
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600030A RID: 778
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600030B RID: 779
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600030C RID: 780
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetX([In] float Increment);

		// Token: 0x0600030D RID: 781
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetY([In] float Increment);

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600030E RID: 782
		// (set) Token: 0x0600030F RID: 783
		[DispId(100)]
		ColorFormat ForeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000310 RID: 784
		// (set) Token: 0x06000311 RID: 785
		[DispId(101)]
		MsoTriState Obscured { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000312 RID: 786
		// (set) Token: 0x06000313 RID: 787
		[DispId(102)]
		float OffsetX { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000314 RID: 788
		// (set) Token: 0x06000315 RID: 789
		[DispId(103)]
		float OffsetY { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000316 RID: 790
		// (set) Token: 0x06000317 RID: 791
		[DispId(104)]
		float Transparency { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000318 RID: 792
		// (set) Token: 0x06000319 RID: 793
		[DispId(105)]
		MsoShadowType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600031A RID: 794
		// (set) Token: 0x0600031B RID: 795
		[DispId(106)]
		MsoTriState Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600031C RID: 796
		// (set) Token: 0x0600031D RID: 797
		[DispId(107)]
		MsoShadowStyle Style { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600031E RID: 798
		// (set) Token: 0x0600031F RID: 799
		[DispId(108)]
		float Blur { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000320 RID: 800
		// (set) Token: 0x06000321 RID: 801
		[DispId(109)]
		float Size { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000322 RID: 802
		// (set) Token: 0x06000323 RID: 803
		[DispId(110)]
		MsoTriState RotateWithShape { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
