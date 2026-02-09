using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000218 RID: 536
	[TypeLibType(4288)]
	[Guid("000209E3-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DefaultWebOptions
	{
		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06001952 RID: 6482
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06001953 RID: 6483
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06001954 RID: 6484
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06001955 RID: 6485
		// (set) Token: 0x06001956 RID: 6486
		[DispId(1)]
		bool OptimizeForBrowser { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06001957 RID: 6487
		// (set) Token: 0x06001958 RID: 6488
		[DispId(2)]
		WdBrowserLevel BrowserLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06001959 RID: 6489
		// (set) Token: 0x0600195A RID: 6490
		[DispId(3)]
		bool RelyOnCSS { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x0600195B RID: 6491
		// (set) Token: 0x0600195C RID: 6492
		[DispId(4)]
		bool OrganizeInFolder { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x0600195D RID: 6493
		// (set) Token: 0x0600195E RID: 6494
		[DispId(5)]
		bool UpdateLinksOnSave { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x0600195F RID: 6495
		// (set) Token: 0x06001960 RID: 6496
		[DispId(6)]
		bool UseLongFileNames { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06001961 RID: 6497
		// (set) Token: 0x06001962 RID: 6498
		[DispId(7)]
		bool CheckIfOfficeIsHTMLEditor { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06001963 RID: 6499
		// (set) Token: 0x06001964 RID: 6500
		[DispId(8)]
		bool CheckIfWordIsDefaultHTMLEditor { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06001965 RID: 6501
		// (set) Token: 0x06001966 RID: 6502
		[DispId(9)]
		bool RelyOnVML { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06001967 RID: 6503
		// (set) Token: 0x06001968 RID: 6504
		[DispId(10)]
		bool AllowPNG { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06001969 RID: 6505
		// (set) Token: 0x0600196A RID: 6506
		[DispId(11)]
		MsoScreenSize ScreenSize { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x0600196B RID: 6507
		// (set) Token: 0x0600196C RID: 6508
		[DispId(12)]
		int PixelsPerInch { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x0600196D RID: 6509
		// (set) Token: 0x0600196E RID: 6510
		[DispId(13)]
		MsoEncoding Encoding { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x0600196F RID: 6511
		// (set) Token: 0x06001970 RID: 6512
		[DispId(14)]
		bool AlwaysSaveInDefaultEncoding { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06001971 RID: 6513
		[DispId(15)]
		WebPageFonts Fonts { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06001972 RID: 6514
		[DispId(16)]
		string FolderSuffix { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06001973 RID: 6515
		// (set) Token: 0x06001974 RID: 6516
		[DispId(17)]
		MsoTargetBrowser TargetBrowser { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06001975 RID: 6517
		// (set) Token: 0x06001976 RID: 6518
		[DispId(18)]
		bool SaveNewWebPagesAsWebArchives { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
