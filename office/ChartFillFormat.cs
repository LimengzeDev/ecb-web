using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001A8 RID: 424
	[TypeLibType(4304)]
	[Guid("000C171C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ChartFillFormat
	{
		// Token: 0x06000D22 RID: 3362
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] int Style, [In] int Variant, [In] float Degree);

		// Token: 0x06000D23 RID: 3363
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] int Style, [In] int Variant);

		// Token: 0x06000D24 RID: 3364
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] int PresetTexture);

		// Token: 0x06000D25 RID: 3365
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x06000D26 RID: 3366
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] int Pattern);

		// Token: 0x06000D27 RID: 3367
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.Struct)] [In] object PictureFile, [MarshalAs(UnmanagedType.Struct)] [In] object PictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] object PictureStackUnit, [MarshalAs(UnmanagedType.Struct)] [In] object PicturePlacement);

		// Token: 0x06000D28 RID: 3368
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x06000D29 RID: 3369
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] int Style, [In] int Variant, [In] int PresetGradientType);

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06000D2A RID: 3370
		[DispId(1610743816)]
		ChartColorFormat BackColor { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06000D2B RID: 3371
		[DispId(1610743817)]
		ChartColorFormat ForeColor { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06000D2C RID: 3372
		[DispId(1610743818)]
		int GradientColorType { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06000D2D RID: 3373
		[DispId(1610743819)]
		float GradientDegree { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06000D2E RID: 3374
		[DispId(1610743820)]
		int GradientStyle { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06000D2F RID: 3375
		[DispId(1610743821)]
		int GradientVariant { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06000D30 RID: 3376
		[DispId(1610743822)]
		int Pattern { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06000D31 RID: 3377
		[DispId(1610743823)]
		int PresetGradientType { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06000D32 RID: 3378
		[DispId(1610743824)]
		int PresetTexture { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06000D33 RID: 3379
		[DispId(1610743825)]
		string TextureName { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06000D34 RID: 3380
		[DispId(1610743826)]
		int TextureType { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06000D35 RID: 3381
		[DispId(1610743827)]
		int Type { [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06000D37 RID: 3383
		// (set) Token: 0x06000D36 RID: 3382
		[DispId(1610743828)]
		int Visible { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06000D38 RID: 3384
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06000D39 RID: 3385
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06000D3A RID: 3386
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
