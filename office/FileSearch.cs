using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000086 RID: 134
	[TypeLibType(4176)]
	[Guid("000C0332-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileSearch : _IMsoDispObj
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600054E RID: 1358
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600054F RID: 1359
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000550 RID: 1360
		// (set) Token: 0x06000551 RID: 1361
		[DispId(1)]
		bool SearchSubFolders { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000552 RID: 1362
		// (set) Token: 0x06000553 RID: 1363
		[DispId(2)]
		bool MatchTextExactly { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000554 RID: 1364
		// (set) Token: 0x06000555 RID: 1365
		[DispId(3)]
		bool MatchAllWordForms { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000556 RID: 1366
		// (set) Token: 0x06000557 RID: 1367
		[DispId(4)]
		string FileName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000558 RID: 1368
		// (set) Token: 0x06000559 RID: 1369
		[DispId(5)]
		MsoFileType FileType { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600055A RID: 1370
		// (set) Token: 0x0600055B RID: 1371
		[DispId(6)]
		MsoLastModified LastModified { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600055C RID: 1372
		// (set) Token: 0x0600055D RID: 1373
		[DispId(7)]
		string TextOrProperty { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600055E RID: 1374
		// (set) Token: 0x0600055F RID: 1375
		[DispId(8)]
		string LookIn { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000560 RID: 1376
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Execute([In] MsoSortBy SortBy = MsoSortBy.msoSortByFileName, [In] MsoSortOrder SortOrder = MsoSortOrder.msoSortOrderAscending, [In] bool AlwaysAccurate = true);

		// Token: 0x06000561 RID: 1377
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewSearch();

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000562 RID: 1378
		[DispId(11)]
		FoundFiles FoundFiles { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000563 RID: 1379
		[DispId(12)]
		PropertyTests PropertyTests { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000564 RID: 1380
		[DispId(13)]
		SearchScopes SearchScopes { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000565 RID: 1381
		[DispId(14)]
		SearchFolders SearchFolders { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000566 RID: 1382
		[DispId(16)]
		FileTypes FileTypes { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000567 RID: 1383
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshScopes();
	}
}
