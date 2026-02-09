using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200019F RID: 415
	[Guid("00024459-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IGraphic
	{
		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06001D4D RID: 7501
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06001D4E RID: 7502
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06001D4F RID: 7503
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06001D50 RID: 7504
		// (set) Token: 0x06001D51 RID: 7505
		[DispId(2194)]
		float Brightness { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06001D52 RID: 7506
		// (set) Token: 0x06001D53 RID: 7507
		[DispId(2195)]
		MsoPictureColorType ColorType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06001D54 RID: 7508
		// (set) Token: 0x06001D55 RID: 7509
		[DispId(2196)]
		float Contrast { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06001D56 RID: 7510
		// (set) Token: 0x06001D57 RID: 7511
		[DispId(2197)]
		float CropBottom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06001D58 RID: 7512
		// (set) Token: 0x06001D59 RID: 7513
		[DispId(2198)]
		float CropLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06001D5A RID: 7514
		// (set) Token: 0x06001D5B RID: 7515
		[DispId(2199)]
		float CropRight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06001D5C RID: 7516
		// (set) Token: 0x06001D5D RID: 7517
		[DispId(2200)]
		float CropTop { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06001D5E RID: 7518
		// (set) Token: 0x06001D5F RID: 7519
		[DispId(1415)]
		string Filename { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06001D60 RID: 7520
		// (set) Token: 0x06001D61 RID: 7521
		[DispId(123)]
		float Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06001D62 RID: 7522
		// (set) Token: 0x06001D63 RID: 7523
		[DispId(1700)]
		MsoTriState LockAspectRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06001D64 RID: 7524
		// (set) Token: 0x06001D65 RID: 7525
		[DispId(122)]
		float Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
