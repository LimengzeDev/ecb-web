using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200007C RID: 124
	[DefaultMember("SearchPath")]
	[Guid("000C0337-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IFind
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600050B RID: 1291
		// (set) Token: 0x06000521 RID: 1313
		[DispId(0)]
		[IndexerName("SearchPath")]
		string SearchPath { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600050C RID: 1292
		// (set) Token: 0x06000522 RID: 1314
		[DispId(1610743809)]
		string Name { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600050D RID: 1293
		// (set) Token: 0x06000523 RID: 1315
		[DispId(1610743810)]
		bool SubDir { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600050E RID: 1294
		// (set) Token: 0x06000524 RID: 1316
		[DispId(1610743811)]
		string Title { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600050F RID: 1295
		// (set) Token: 0x06000525 RID: 1317
		[DispId(1610743812)]
		string Author { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000510 RID: 1296
		// (set) Token: 0x06000526 RID: 1318
		[DispId(1610743813)]
		string Keywords { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000511 RID: 1297
		// (set) Token: 0x06000527 RID: 1319
		[DispId(1610743814)]
		string Subject { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000512 RID: 1298
		// (set) Token: 0x06000528 RID: 1320
		[DispId(1610743815)]
		MsoFileFindOptions Options { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000513 RID: 1299
		// (set) Token: 0x06000529 RID: 1321
		[DispId(1610743816)]
		bool MatchCase { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000514 RID: 1300
		// (set) Token: 0x0600052A RID: 1322
		[DispId(1610743817)]
		string Text { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000515 RID: 1301
		// (set) Token: 0x0600052B RID: 1323
		[DispId(1610743818)]
		bool PatternMatch { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000516 RID: 1302
		// (set) Token: 0x0600052C RID: 1324
		[DispId(1610743819)]
		object DateSavedFrom { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000517 RID: 1303
		// (set) Token: 0x0600052D RID: 1325
		[DispId(1610743820)]
		object DateSavedTo { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000518 RID: 1304
		// (set) Token: 0x0600052E RID: 1326
		[DispId(1610743821)]
		string SavedBy { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000519 RID: 1305
		// (set) Token: 0x0600052F RID: 1327
		[DispId(1610743822)]
		object DateCreatedFrom { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600051A RID: 1306
		// (set) Token: 0x06000530 RID: 1328
		[DispId(1610743823)]
		object DateCreatedTo { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600051B RID: 1307
		// (set) Token: 0x06000531 RID: 1329
		[DispId(1610743824)]
		MsoFileFindView View { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600051C RID: 1308
		// (set) Token: 0x06000532 RID: 1330
		[DispId(1610743825)]
		MsoFileFindSortBy SortBy { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600051D RID: 1309
		// (set) Token: 0x06000533 RID: 1331
		[DispId(1610743826)]
		MsoFileFindListBy ListBy { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600051E RID: 1310
		// (set) Token: 0x06000534 RID: 1332
		[DispId(1610743827)]
		int SelectedFile { [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600051F RID: 1311
		[DispId(1610743828)]
		IFoundFiles Results { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000520 RID: 1312
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show();

		// Token: 0x06000535 RID: 1333
		[DispId(1610743850)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000536 RID: 1334
		[DispId(1610743851)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Load([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x06000537 RID: 1335
		[DispId(1610743852)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x06000538 RID: 1336
		[DispId(1610743853)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000539 RID: 1337
		// (set) Token: 0x0600053A RID: 1338
		[DispId(1610743854)]
		int FileType { [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
