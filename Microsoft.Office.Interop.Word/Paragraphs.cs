using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000DF RID: 223
	[Guid("00020958-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Paragraphs : IEnumerable
	{
		// Token: 0x06000503 RID: 1283
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000504 RID: 1284
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000505 RID: 1285
		[DispId(3)]
		Paragraph First { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000506 RID: 1286
		[DispId(4)]
		Paragraph Last { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000507 RID: 1287
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000508 RID: 1288
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000509 RID: 1289
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600050A RID: 1290
		// (set) Token: 0x0600050B RID: 1291
		[DispId(1102)]
		ParagraphFormat Format { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600050C RID: 1292
		// (set) Token: 0x0600050D RID: 1293
		[DispId(1103)]
		TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600050E RID: 1294
		// (set) Token: 0x0600050F RID: 1295
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000510 RID: 1296
		// (set) Token: 0x06000511 RID: 1297
		[DispId(100)]
		object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000512 RID: 1298
		// (set) Token: 0x06000513 RID: 1299
		[DispId(101)]
		WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000514 RID: 1300
		// (set) Token: 0x06000515 RID: 1301
		[DispId(102)]
		int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000516 RID: 1302
		// (set) Token: 0x06000517 RID: 1303
		[DispId(103)]
		int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000518 RID: 1304
		// (set) Token: 0x06000519 RID: 1305
		[DispId(104)]
		int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600051A RID: 1306
		// (set) Token: 0x0600051B RID: 1307
		[DispId(105)]
		int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600051C RID: 1308
		// (set) Token: 0x0600051D RID: 1309
		[DispId(106)]
		float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600051E RID: 1310
		// (set) Token: 0x0600051F RID: 1311
		[DispId(107)]
		float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000520 RID: 1312
		// (set) Token: 0x06000521 RID: 1313
		[DispId(108)]
		float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000522 RID: 1314
		// (set) Token: 0x06000523 RID: 1315
		[DispId(109)]
		float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000524 RID: 1316
		// (set) Token: 0x06000525 RID: 1317
		[DispId(110)]
		WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000526 RID: 1318
		// (set) Token: 0x06000527 RID: 1319
		[DispId(111)]
		float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000528 RID: 1320
		// (set) Token: 0x06000529 RID: 1321
		[DispId(112)]
		float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600052A RID: 1322
		// (set) Token: 0x0600052B RID: 1323
		[DispId(113)]
		int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600052C RID: 1324
		// (set) Token: 0x0600052D RID: 1325
		[DispId(114)]
		int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600052E RID: 1326
		[DispId(116)]
		Shading Shading { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600052F RID: 1327
		// (set) Token: 0x06000530 RID: 1328
		[DispId(117)]
		int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000531 RID: 1329
		// (set) Token: 0x06000532 RID: 1330
		[DispId(118)]
		int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000533 RID: 1331
		// (set) Token: 0x06000534 RID: 1332
		[DispId(119)]
		int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000535 RID: 1333
		// (set) Token: 0x06000536 RID: 1334
		[DispId(120)]
		int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000537 RID: 1335
		// (set) Token: 0x06000538 RID: 1336
		[DispId(121)]
		int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000539 RID: 1337
		// (set) Token: 0x0600053A RID: 1338
		[DispId(122)]
		int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600053B RID: 1339
		// (set) Token: 0x0600053C RID: 1340
		[DispId(123)]
		WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600053D RID: 1341
		// (set) Token: 0x0600053E RID: 1342
		[DispId(124)]
		int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600053F RID: 1343
		// (set) Token: 0x06000540 RID: 1344
		[DispId(125)]
		int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000541 RID: 1345
		// (set) Token: 0x06000542 RID: 1346
		[DispId(202)]
		WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D0 RID: 720
		[DispId(0)]
		Paragraph this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000544 RID: 1348
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Paragraph Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000545 RID: 1349
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CloseUp();

		// Token: 0x06000546 RID: 1350
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenUp();

		// Token: 0x06000547 RID: 1351
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOrCloseUp();

		// Token: 0x06000548 RID: 1352
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabHangingIndent([In] short Count);

		// Token: 0x06000549 RID: 1353
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabIndent([In] short Count);

		// Token: 0x0600054A RID: 1354
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x0600054B RID: 1355
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space1();

		// Token: 0x0600054C RID: 1356
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space15();

		// Token: 0x0600054D RID: 1357
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space2();

		// Token: 0x0600054E RID: 1358
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentCharWidth([In] short Count);

		// Token: 0x0600054F RID: 1359
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x06000550 RID: 1360
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlinePromote();

		// Token: 0x06000551 RID: 1361
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlineDemote();

		// Token: 0x06000552 RID: 1362
		[DispId(326)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlineDemoteToBody();

		// Token: 0x06000553 RID: 1363
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Indent();

		// Token: 0x06000554 RID: 1364
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Outdent();

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000555 RID: 1365
		// (set) Token: 0x06000556 RID: 1366
		[DispId(126)]
		float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000557 RID: 1367
		// (set) Token: 0x06000558 RID: 1368
		[DispId(127)]
		float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000559 RID: 1369
		// (set) Token: 0x0600055A RID: 1370
		[DispId(128)]
		float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600055B RID: 1371
		// (set) Token: 0x0600055C RID: 1372
		[DispId(129)]
		float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600055D RID: 1373
		// (set) Token: 0x0600055E RID: 1374
		[DispId(130)]
		float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600055F RID: 1375
		// (set) Token: 0x06000560 RID: 1376
		[DispId(131)]
		WdReadingOrder ReadingOrder { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000561 RID: 1377
		// (set) Token: 0x06000562 RID: 1378
		[DispId(132)]
		int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000563 RID: 1379
		// (set) Token: 0x06000564 RID: 1380
		[DispId(133)]
		int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000565 RID: 1381
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncreaseSpacing();

		// Token: 0x06000566 RID: 1382
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DecreaseSpacing();
	}
}
