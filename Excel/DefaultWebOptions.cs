using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200018F RID: 399
	[TypeLibType(4288)]
	[Guid("00024448-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DefaultWebOptions
	{
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06001C41 RID: 7233
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06001C42 RID: 7234
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06001C43 RID: 7235
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06001C44 RID: 7236
		// (set) Token: 0x06001C45 RID: 7237
		[DispId(1899)]
		bool RelyOnCSS { [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06001C46 RID: 7238
		// (set) Token: 0x06001C47 RID: 7239
		[DispId(1900)]
		bool SaveHiddenData { [DispId(1900)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1900)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06001C48 RID: 7240
		// (set) Token: 0x06001C49 RID: 7241
		[DispId(1901)]
		bool LoadPictures { [DispId(1901)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1901)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06001C4A RID: 7242
		// (set) Token: 0x06001C4B RID: 7243
		[DispId(1902)]
		bool OrganizeInFolder { [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06001C4C RID: 7244
		// (set) Token: 0x06001C4D RID: 7245
		[DispId(1903)]
		bool UpdateLinksOnSave { [DispId(1903)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1903)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06001C4E RID: 7246
		// (set) Token: 0x06001C4F RID: 7247
		[DispId(1904)]
		bool UseLongFileNames { [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06001C50 RID: 7248
		// (set) Token: 0x06001C51 RID: 7249
		[DispId(1905)]
		bool CheckIfOfficeIsHTMLEditor { [DispId(1905)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1905)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06001C52 RID: 7250
		// (set) Token: 0x06001C53 RID: 7251
		[DispId(1906)]
		bool DownloadComponents { [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06001C54 RID: 7252
		// (set) Token: 0x06001C55 RID: 7253
		[DispId(1907)]
		bool RelyOnVML { [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06001C56 RID: 7254
		// (set) Token: 0x06001C57 RID: 7255
		[DispId(1908)]
		bool AllowPNG { [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06001C58 RID: 7256
		// (set) Token: 0x06001C59 RID: 7257
		[DispId(1909)]
		MsoScreenSize ScreenSize { [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06001C5A RID: 7258
		// (set) Token: 0x06001C5B RID: 7259
		[DispId(1910)]
		int PixelsPerInch { [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06001C5C RID: 7260
		// (set) Token: 0x06001C5D RID: 7261
		[DispId(1911)]
		string LocationOfComponents { [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06001C5E RID: 7262
		// (set) Token: 0x06001C5F RID: 7263
		[DispId(1822)]
		MsoEncoding Encoding { [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06001C60 RID: 7264
		// (set) Token: 0x06001C61 RID: 7265
		[DispId(1912)]
		bool AlwaysSaveInDefaultEncoding { [DispId(1912)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1912)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06001C62 RID: 7266
		[DispId(1913)]
		WebPageFonts Fonts { [DispId(1913)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06001C63 RID: 7267
		[DispId(1914)]
		string FolderSuffix { [DispId(1914)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06001C64 RID: 7268
		// (set) Token: 0x06001C65 RID: 7269
		[DispId(2179)]
		MsoTargetBrowser TargetBrowser { [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06001C66 RID: 7270
		// (set) Token: 0x06001C67 RID: 7271
		[DispId(2180)]
		bool SaveNewWebPagesAsWebArchives { [DispId(2180)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2180)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
