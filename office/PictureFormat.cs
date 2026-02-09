using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000060 RID: 96
	[TypeLibType(4304)]
	[Guid("000C031A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PictureFormat : _IMsoDispObj
	{
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060002F1 RID: 753
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060002F2 RID: 754
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060002F3 RID: 755
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002F4 RID: 756
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementBrightness([In] float Increment);

		// Token: 0x060002F5 RID: 757
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementContrast([In] float Increment);

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060002F6 RID: 758
		// (set) Token: 0x060002F7 RID: 759
		[DispId(100)]
		float Brightness { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060002F8 RID: 760
		// (set) Token: 0x060002F9 RID: 761
		[DispId(101)]
		MsoPictureColorType ColorType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060002FA RID: 762
		// (set) Token: 0x060002FB RID: 763
		[DispId(102)]
		float Contrast { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060002FC RID: 764
		// (set) Token: 0x060002FD RID: 765
		[DispId(103)]
		float CropBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060002FE RID: 766
		// (set) Token: 0x060002FF RID: 767
		[DispId(104)]
		float CropLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000300 RID: 768
		// (set) Token: 0x06000301 RID: 769
		[DispId(105)]
		float CropRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000302 RID: 770
		// (set) Token: 0x06000303 RID: 771
		[DispId(106)]
		float CropTop { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000304 RID: 772
		// (set) Token: 0x06000305 RID: 773
		[DispId(107)]
		[ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		int TransparencyColor { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Microsoft.Office.Core.MsoRGBType")] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Microsoft.Office.Core.MsoRGBType")] [param: In] set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000306 RID: 774
		// (set) Token: 0x06000307 RID: 775
		[DispId(108)]
		MsoTriState TransparentBackground { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000308 RID: 776
		[DispId(109)]
		Crop Crop { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
