using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000190 RID: 400
	[TypeLibType(4288)]
	[Guid("00024449-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebOptions
	{
		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06001C68 RID: 7272
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06001C69 RID: 7273
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06001C6A RID: 7274
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06001C6B RID: 7275
		// (set) Token: 0x06001C6C RID: 7276
		[DispId(1899)]
		bool RelyOnCSS { [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06001C6D RID: 7277
		// (set) Token: 0x06001C6E RID: 7278
		[DispId(1902)]
		bool OrganizeInFolder { [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06001C6F RID: 7279
		// (set) Token: 0x06001C70 RID: 7280
		[DispId(1904)]
		bool UseLongFileNames { [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06001C71 RID: 7281
		// (set) Token: 0x06001C72 RID: 7282
		[DispId(1906)]
		bool DownloadComponents { [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06001C73 RID: 7283
		// (set) Token: 0x06001C74 RID: 7284
		[DispId(1907)]
		bool RelyOnVML { [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06001C75 RID: 7285
		// (set) Token: 0x06001C76 RID: 7286
		[DispId(1908)]
		bool AllowPNG { [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06001C77 RID: 7287
		// (set) Token: 0x06001C78 RID: 7288
		[DispId(1909)]
		MsoScreenSize ScreenSize { [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06001C79 RID: 7289
		// (set) Token: 0x06001C7A RID: 7290
		[DispId(1910)]
		int PixelsPerInch { [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06001C7B RID: 7291
		// (set) Token: 0x06001C7C RID: 7292
		[DispId(1911)]
		string LocationOfComponents { [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06001C7D RID: 7293
		// (set) Token: 0x06001C7E RID: 7294
		[DispId(1822)]
		MsoEncoding Encoding { [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06001C7F RID: 7295
		[DispId(1914)]
		string FolderSuffix { [DispId(1914)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C80 RID: 7296
		[DispId(1915)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseDefaultFolderSuffix();

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06001C81 RID: 7297
		// (set) Token: 0x06001C82 RID: 7298
		[DispId(2179)]
		MsoTargetBrowser TargetBrowser { [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
