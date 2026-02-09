using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000109 RID: 265
	[Guid("0002092C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("NameLocal")]
	[ComImport]
	public interface Style
	{
		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000957 RID: 2391
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000958 RID: 2392
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000959 RID: 2393
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600095A RID: 2394
		// (set) Token: 0x0600095B RID: 2395
		[DispId(0)]
		[IndexerName("NameLocal")]
		string NameLocal { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600095C RID: 2396
		// (set) Token: 0x0600095D RID: 2397
		[DispId(1)]
		object BaseStyle { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600095E RID: 2398
		[DispId(2)]
		string Description { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x0600095F RID: 2399
		[DispId(3)]
		WdStyleType Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000960 RID: 2400
		[DispId(4)]
		bool BuiltIn { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000961 RID: 2401
		// (set) Token: 0x06000962 RID: 2402
		[DispId(5)]
		object NextParagraphStyle { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000963 RID: 2403
		[DispId(6)]
		bool InUse { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000964 RID: 2404
		[DispId(7)]
		Shading Shading { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000965 RID: 2405
		// (set) Token: 0x06000966 RID: 2406
		[DispId(8)]
		Borders Borders { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000967 RID: 2407
		// (set) Token: 0x06000968 RID: 2408
		[DispId(9)]
		ParagraphFormat ParagraphFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000969 RID: 2409
		// (set) Token: 0x0600096A RID: 2410
		[DispId(10)]
		Font Font { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600096B RID: 2411
		[DispId(11)]
		Frame Frame { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600096C RID: 2412
		// (set) Token: 0x0600096D RID: 2413
		[DispId(12)]
		WdLanguageID LanguageID { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600096E RID: 2414
		// (set) Token: 0x0600096F RID: 2415
		[DispId(13)]
		bool AutomaticallyUpdate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000970 RID: 2416
		[DispId(14)]
		ListTemplate ListTemplate { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000971 RID: 2417
		[DispId(15)]
		int ListLevelNumber { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000972 RID: 2418
		// (set) Token: 0x06000973 RID: 2419
		[DispId(16)]
		WdLanguageID LanguageIDFarEast { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000974 RID: 2420
		// (set) Token: 0x06000975 RID: 2421
		[DispId(17)]
		bool Hidden { [TypeLibFunc(64)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000976 RID: 2422
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000977 RID: 2423
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LinkToListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ListLevelNumber);

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000978 RID: 2424
		// (set) Token: 0x06000979 RID: 2425
		[DispId(18)]
		int NoProofing { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x0600097A RID: 2426
		// (set) Token: 0x0600097B RID: 2427
		[DispId(104)]
		object LinkStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600097C RID: 2428
		// (set) Token: 0x0600097D RID: 2429
		[DispId(19)]
		bool Visibility { [TypeLibFunc(64)] [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600097E RID: 2430
		// (set) Token: 0x0600097F RID: 2431
		[DispId(20)]
		bool NoSpaceBetweenParagraphsOfSameStyle { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000980 RID: 2432
		[DispId(21)]
		TableStyle Table { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000981 RID: 2433
		// (set) Token: 0x06000982 RID: 2434
		[DispId(22)]
		bool Locked { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
