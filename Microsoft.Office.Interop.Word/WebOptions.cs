using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000219 RID: 537
	[TypeLibType(4288)]
	[Guid("000209E4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebOptions
	{
		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06001977 RID: 6519
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06001978 RID: 6520
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06001979 RID: 6521
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x0600197A RID: 6522
		// (set) Token: 0x0600197B RID: 6523
		[DispId(1)]
		bool OptimizeForBrowser { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x0600197C RID: 6524
		// (set) Token: 0x0600197D RID: 6525
		[DispId(2)]
		WdBrowserLevel BrowserLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x0600197E RID: 6526
		// (set) Token: 0x0600197F RID: 6527
		[DispId(3)]
		bool RelyOnCSS { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06001980 RID: 6528
		// (set) Token: 0x06001981 RID: 6529
		[DispId(4)]
		bool OrganizeInFolder { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06001982 RID: 6530
		// (set) Token: 0x06001983 RID: 6531
		[DispId(5)]
		bool UseLongFileNames { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06001984 RID: 6532
		// (set) Token: 0x06001985 RID: 6533
		[DispId(6)]
		bool RelyOnVML { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06001986 RID: 6534
		// (set) Token: 0x06001987 RID: 6535
		[DispId(7)]
		bool AllowPNG { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06001988 RID: 6536
		// (set) Token: 0x06001989 RID: 6537
		[DispId(8)]
		MsoScreenSize ScreenSize { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x0600198A RID: 6538
		// (set) Token: 0x0600198B RID: 6539
		[DispId(9)]
		int PixelsPerInch { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x0600198C RID: 6540
		// (set) Token: 0x0600198D RID: 6541
		[DispId(10)]
		MsoEncoding Encoding { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x0600198E RID: 6542
		[DispId(11)]
		string FolderSuffix { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600198F RID: 6543
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseDefaultFolderSuffix();

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06001990 RID: 6544
		// (set) Token: 0x06001991 RID: 6545
		[DispId(12)]
		MsoTargetBrowser TargetBrowser { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
