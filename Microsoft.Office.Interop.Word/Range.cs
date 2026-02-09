using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D6 RID: 214
	[Guid("0002095E-0000-0000-C000-000000000046")]
	[DefaultMember("Text")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Range
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060003A0 RID: 928
		// (set) Token: 0x060003A1 RID: 929
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060003A2 RID: 930
		// (set) Token: 0x060003A3 RID: 931
		[DispId(2)]
		Range FormattedText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060003A4 RID: 932
		// (set) Token: 0x060003A5 RID: 933
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060003A6 RID: 934
		// (set) Token: 0x060003A7 RID: 935
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060003A8 RID: 936
		// (set) Token: 0x060003A9 RID: 937
		[DispId(5)]
		Font Font { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060003AA RID: 938
		[DispId(6)]
		Range Duplicate { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060003AB RID: 939
		[DispId(7)]
		WdStoryType StoryType { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060003AC RID: 940
		[DispId(50)]
		Tables Tables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060003AD RID: 941
		[DispId(51)]
		Words Words { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060003AE RID: 942
		[DispId(52)]
		Sentences Sentences { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060003AF RID: 943
		[DispId(53)]
		Characters Characters { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060003B0 RID: 944
		[DispId(54)]
		Footnotes Footnotes { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060003B1 RID: 945
		[DispId(55)]
		Endnotes Endnotes { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060003B2 RID: 946
		[DispId(56)]
		Comments Comments { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060003B3 RID: 947
		[DispId(57)]
		Cells Cells { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060003B4 RID: 948
		[DispId(58)]
		Sections Sections { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060003B5 RID: 949
		[DispId(59)]
		Paragraphs Paragraphs { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060003B6 RID: 950
		// (set) Token: 0x060003B7 RID: 951
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060003B8 RID: 952
		[DispId(61)]
		Shading Shading { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060003B9 RID: 953
		// (set) Token: 0x060003BA RID: 954
		[DispId(62)]
		TextRetrievalMode TextRetrievalMode { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060003BB RID: 955
		[DispId(64)]
		Fields Fields { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060003BC RID: 956
		[DispId(65)]
		FormFields FormFields { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060003BD RID: 957
		[DispId(66)]
		Frames Frames { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060003BE RID: 958
		// (set) Token: 0x060003BF RID: 959
		[DispId(1102)]
		ParagraphFormat ParagraphFormat { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060003C0 RID: 960
		[DispId(68)]
		ListFormat ListFormat { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060003C1 RID: 961
		[DispId(75)]
		Bookmarks Bookmarks { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060003C2 RID: 962
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060003C3 RID: 963
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060003C4 RID: 964
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060003C5 RID: 965
		// (set) Token: 0x060003C6 RID: 966
		[DispId(130)]
		int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060003C7 RID: 967
		// (set) Token: 0x060003C8 RID: 968
		[DispId(131)]
		int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060003C9 RID: 969
		// (set) Token: 0x060003CA RID: 970
		[DispId(139)]
		WdUnderline Underline { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060003CB RID: 971
		// (set) Token: 0x060003CC RID: 972
		[DispId(140)]
		WdEmphasisMark EmphasisMark { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060003CD RID: 973
		// (set) Token: 0x060003CE RID: 974
		[DispId(141)]
		bool DisableCharacterSpaceGrid { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060003CF RID: 975
		[DispId(150)]
		Revisions Revisions { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060003D0 RID: 976
		// (set) Token: 0x060003D1 RID: 977
		[DispId(151)]
		object Style { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060003D2 RID: 978
		[DispId(152)]
		int StoryLength { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060003D3 RID: 979
		// (set) Token: 0x060003D4 RID: 980
		[DispId(153)]
		WdLanguageID LanguageID { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060003D5 RID: 981
		[DispId(155)]
		SynonymInfo SynonymInfo { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060003D6 RID: 982
		[DispId(156)]
		Hyperlinks Hyperlinks { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060003D7 RID: 983
		[DispId(157)]
		ListParagraphs ListParagraphs { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060003D8 RID: 984
		[DispId(159)]
		Subdocuments Subdocuments { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060003D9 RID: 985
		// (set) Token: 0x060003DA RID: 986
		[DispId(260)]
		bool GrammarChecked { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060003DB RID: 987
		// (set) Token: 0x060003DC RID: 988
		[DispId(261)]
		bool SpellingChecked { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060003DD RID: 989
		// (set) Token: 0x060003DE RID: 990
		[DispId(301)]
		WdColorIndex HighlightColorIndex { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060003DF RID: 991
		[DispId(302)]
		Columns Columns { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060003E0 RID: 992
		[DispId(303)]
		Rows Rows { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060003E1 RID: 993
		[DispId(304)]
		int CanEdit { [TypeLibFunc(64)] [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060003E2 RID: 994
		[DispId(305)]
		int CanPaste { [TypeLibFunc(64)] [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060003E3 RID: 995
		[DispId(307)]
		bool IsEndOfRowMark { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060003E4 RID: 996
		[DispId(308)]
		int BookmarkID { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060003E5 RID: 997
		[DispId(309)]
		int PreviousBookmarkID { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060003E6 RID: 998
		[DispId(262)]
		Find Find { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060003E7 RID: 999
		// (set) Token: 0x060003E8 RID: 1000
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060003E9 RID: 1001
		[DispId(311)]
		ShapeRange ShapeRange { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060003EA RID: 1002
		// (set) Token: 0x060003EB RID: 1003
		[DispId(312)]
		WdCharacterCase Case { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060003EC RID: 1004
		[DispId(313)]
		object Information { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060003ED RID: 1005
		[DispId(314)]
		ReadabilityStatistics ReadabilityStatistics { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060003EE RID: 1006
		[DispId(315)]
		ProofreadingErrors GrammaticalErrors { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060003EF RID: 1007
		[DispId(316)]
		ProofreadingErrors SpellingErrors { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060003F0 RID: 1008
		// (set) Token: 0x060003F1 RID: 1009
		[DispId(317)]
		WdTextOrientation Orientation { [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060003F2 RID: 1010
		[DispId(319)]
		InlineShapes InlineShapes { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060003F3 RID: 1011
		[DispId(320)]
		Range NextStoryRange { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060003F4 RID: 1012
		// (set) Token: 0x060003F5 RID: 1013
		[DispId(321)]
		WdLanguageID LanguageIDFarEast { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060003F6 RID: 1014
		// (set) Token: 0x060003F7 RID: 1015
		[DispId(322)]
		WdLanguageID LanguageIDOther { [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060003F8 RID: 1016
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060003F9 RID: 1017
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRange([In] int Start, [In] int End);

		// Token: 0x060003FA RID: 1018
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Collapse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Direction);

		// Token: 0x060003FB RID: 1019
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBefore([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x060003FC RID: 1020
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAfter([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x060003FD RID: 1021
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x060003FE RID: 1022
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x060003FF RID: 1023
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000400 RID: 1024
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000401 RID: 1025
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000402 RID: 1026
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000403 RID: 1027
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEnd([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000404 RID: 1028
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000405 RID: 1029
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000406 RID: 1030
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000407 RID: 1031
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000408 RID: 1032
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000409 RID: 1033
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600040A RID: 1034
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x0600040B RID: 1035
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x0600040C RID: 1036
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x0600040D RID: 1037
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBreak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type);

		// Token: 0x0600040E RID: 1038
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Attachment);

		// Token: 0x0600040F RID: 1039
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InStory([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000410 RID: 1040
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000411 RID: 1041
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000412 RID: 1042
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WholeStory();

		// Token: 0x06000413 RID: 1043
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Expand([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit);

		// Token: 0x06000414 RID: 1044
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraph();

		// Token: 0x06000415 RID: 1045
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphAfter();

		// Token: 0x06000416 RID: 1046
		[TypeLibFunc(64)]
		[DispId(162)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTableOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x06000417 RID: 1047
		[DispId(163)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTimeOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth);

		// Token: 0x06000418 RID: 1048
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unicode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bias);

		// Token: 0x06000419 RID: 1049
		[TypeLibFunc(64)]
		[DispId(165)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference_2002([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition);

		// Token: 0x0600041A RID: 1050
		[DispId(166)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaptionXP([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position);

		// Token: 0x0600041B RID: 1051
		[DispId(167)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyAsPicture();

		// Token: 0x0600041C RID: 1052
		[DispId(168)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x0600041D RID: 1053
		[DispId(169)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x0600041E RID: 1054
		[DispId(170)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x0600041F RID: 1055
		[DispId(171)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsEqual([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000420 RID: 1056
		[DispId(172)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float Calculate();

		// Token: 0x06000421 RID: 1057
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x06000422 RID: 1058
		[DispId(174)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToNext([In] WdGoToItem What);

		// Token: 0x06000423 RID: 1059
		[DispId(175)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToPrevious([In] WdGoToItem What);

		// Token: 0x06000424 RID: 1060
		[DispId(176)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Placement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x06000425 RID: 1061
		[DispId(177)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LookupNameProperties();

		// Token: 0x06000426 RID: 1062
		[DispId(178)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ComputeStatistics([In] WdStatistic Statistic);

		// Token: 0x06000427 RID: 1063
		[DispId(179)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Relocate([In] int Direction);

		// Token: 0x06000428 RID: 1064
		[DispId(180)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSynonyms();

		// Token: 0x06000429 RID: 1065
		[DispId(181)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SubscribeTo([MarshalAs(UnmanagedType.BStr)] [In] string Edition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x0600042A RID: 1066
		[DispId(182)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Edition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsText);

		// Token: 0x0600042B RID: 1067
		[DispId(183)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAutoText();

		// Token: 0x0600042C RID: 1068
		[DispId(194)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDatabase([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Style, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFields);

		// Token: 0x0600042D RID: 1069
		[DispId(195)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat();

		// Token: 0x0600042E RID: 1070
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckGrammar();

		// Token: 0x0600042F RID: 1071
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06000430 RID: 1072
		[DispId(209)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06000431 RID: 1073
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphBefore();

		// Token: 0x06000432 RID: 1074
		[DispId(219)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextSubdocument();

		// Token: 0x06000433 RID: 1075
		[DispId(220)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousSubdocument();

		// Token: 0x06000434 RID: 1076
		[DispId(221)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertHangulAndHanja([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConversionsMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FastConversion, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CheckHangulEnding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnableRecentOrdering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary);

		// Token: 0x06000435 RID: 1077
		[DispId(222)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAsNestedTable();

		// Token: 0x06000436 RID: 1078
		[DispId(223)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyEnclosure([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Symbol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnclosedText);

		// Token: 0x06000437 RID: 1079
		[DispId(224)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PhoneticGuide([MarshalAs(UnmanagedType.BStr)] [In] string Text, [In] WdPhoneticGuideAlignmentType Alignment = (WdPhoneticGuideAlignmentType)(-1), [In] int Raise = 0, [In] int FontSize = 0, [MarshalAs(UnmanagedType.BStr)] [In] string FontName = "");

		// Token: 0x06000438 RID: 1080
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTime([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CalendarType);

		// Token: 0x06000439 RID: 1081
		[DispId(484)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x0600043A RID: 1082
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x0600043B RID: 1083
		[DispId(498)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTable([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior);

		// Token: 0x0600043C RID: 1084
		[DispId(499)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TCSCConverter([In] WdTCSCConverterDirection WdTCSCConverterDirection = WdTCSCConverterDirection.wdTCSCConverterDirectionAuto, [In] bool CommonTerms = false, [In] bool UseVariants = false);

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600043D RID: 1085
		// (set) Token: 0x0600043E RID: 1086
		[DispId(263)]
		bool LanguageDetected { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600043F RID: 1087
		// (set) Token: 0x06000440 RID: 1088
		[DispId(264)]
		float FitTextWidth { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000441 RID: 1089
		// (set) Token: 0x06000442 RID: 1090
		[DispId(265)]
		WdHorizontalInVerticalType HorizontalInVertical { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000443 RID: 1091
		// (set) Token: 0x06000444 RID: 1092
		[DispId(266)]
		WdTwoLinesInOneType TwoLinesInOne { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000445 RID: 1093
		// (set) Token: 0x06000446 RID: 1094
		[DispId(267)]
		bool CombineCharacters { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000447 RID: 1095
		// (set) Token: 0x06000448 RID: 1096
		[DispId(323)]
		int NoProofing { [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000449 RID: 1097
		[DispId(324)]
		Tables TopLevelTables { [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600044A RID: 1098
		[DispId(325)]
		Scripts Scripts { [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600044B RID: 1099
		// (set) Token: 0x0600044C RID: 1100
		[DispId(326)]
		WdCharacterWidth CharacterWidth { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600044D RID: 1101
		// (set) Token: 0x0600044E RID: 1102
		[DispId(327)]
		WdKana Kana { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600044F RID: 1103
		// (set) Token: 0x06000450 RID: 1104
		[DispId(400)]
		int BoldBi { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000451 RID: 1105
		// (set) Token: 0x06000452 RID: 1106
		[DispId(401)]
		int ItalicBi { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000453 RID: 1107
		// (set) Token: 0x06000454 RID: 1108
		[DispId(405)]
		string ID { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000455 RID: 1109
		[DispId(406)]
		HTMLDivisions HTMLDivisions { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000456 RID: 1110
		[DispId(407)]
		SmartTags SmartTags { [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000457 RID: 1111
		// (set) Token: 0x06000458 RID: 1112
		[DispId(408)]
		bool ShowAll { [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000459 RID: 1113
		[DispId(409)]
		Document Document { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600045A RID: 1114
		[DispId(410)]
		FootnoteOptions FootnoteOptions { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600045B RID: 1115
		[DispId(411)]
		EndnoteOptions EndnoteOptions { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600045C RID: 1116
		[DispId(412)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAndFormat([In] WdRecoveryType Type);

		// Token: 0x0600045D RID: 1117
		[DispId(413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteExcelTable([In] bool LinkedToExcel, [In] bool WordFormatting, [In] bool RTF);

		// Token: 0x0600045E RID: 1118
		[DispId(414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAppendTable();

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600045F RID: 1119
		[DispId(340)]
		XMLNodes XMLNodes { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000460 RID: 1120
		[DispId(341)]
		XMLNode XMLParentNode { [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000461 RID: 1121
		[DispId(343)]
		Editors Editors { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000462 RID: 1122
		[DispId(344)]
		string XML { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000463 RID: 1123
		[DispId(345)]
		object EnhMetaFileBits { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000464 RID: 1124
		[DispId(415)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToEditableRange([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x06000465 RID: 1125
		[DispId(416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertXML([MarshalAs(UnmanagedType.BStr)] [In] string XML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Transform);

		// Token: 0x06000466 RID: 1126
		[DispId(417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaption([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeLabel);

		// Token: 0x06000467 RID: 1127
		[DispId(418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparateNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparatorString);
	}
}
