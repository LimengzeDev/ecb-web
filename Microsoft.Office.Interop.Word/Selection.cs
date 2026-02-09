using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012B RID: 299
	[TypeLibType(4288)]
	[Guid("00020975-0000-0000-C000-000000000046")]
	[DefaultMember("Text")]
	[ComImport]
	public interface Selection
	{
		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06000BEC RID: 3052
		// (set) Token: 0x06000BED RID: 3053
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000BEE RID: 3054
		// (set) Token: 0x06000BEF RID: 3055
		[DispId(2)]
		Range FormattedText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000BF0 RID: 3056
		// (set) Token: 0x06000BF1 RID: 3057
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000BF2 RID: 3058
		// (set) Token: 0x06000BF3 RID: 3059
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000BF4 RID: 3060
		// (set) Token: 0x06000BF5 RID: 3061
		[DispId(5)]
		Font Font { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06000BF6 RID: 3062
		[DispId(6)]
		WdSelectionType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06000BF7 RID: 3063
		[DispId(7)]
		WdStoryType StoryType { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06000BF8 RID: 3064
		// (set) Token: 0x06000BF9 RID: 3065
		[DispId(8)]
		object Style { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000BFA RID: 3066
		[DispId(50)]
		Tables Tables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000BFB RID: 3067
		[DispId(51)]
		Words Words { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000BFC RID: 3068
		[DispId(52)]
		Sentences Sentences { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000BFD RID: 3069
		[DispId(53)]
		Characters Characters { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000BFE RID: 3070
		[DispId(54)]
		Footnotes Footnotes { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000BFF RID: 3071
		[DispId(55)]
		Endnotes Endnotes { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000C00 RID: 3072
		[DispId(56)]
		Comments Comments { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06000C01 RID: 3073
		[DispId(57)]
		Cells Cells { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06000C02 RID: 3074
		[DispId(58)]
		Sections Sections { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000C03 RID: 3075
		[DispId(59)]
		Paragraphs Paragraphs { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000C04 RID: 3076
		// (set) Token: 0x06000C05 RID: 3077
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000C06 RID: 3078
		[DispId(61)]
		Shading Shading { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000C07 RID: 3079
		[DispId(64)]
		Fields Fields { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06000C08 RID: 3080
		[DispId(65)]
		FormFields FormFields { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000C09 RID: 3081
		[DispId(66)]
		Frames Frames { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000C0A RID: 3082
		// (set) Token: 0x06000C0B RID: 3083
		[DispId(1102)]
		ParagraphFormat ParagraphFormat { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06000C0C RID: 3084
		// (set) Token: 0x06000C0D RID: 3085
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06000C0E RID: 3086
		[DispId(75)]
		Bookmarks Bookmarks { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06000C0F RID: 3087
		[DispId(152)]
		int StoryLength { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000C10 RID: 3088
		// (set) Token: 0x06000C11 RID: 3089
		[DispId(153)]
		WdLanguageID LanguageID { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000C12 RID: 3090
		// (set) Token: 0x06000C13 RID: 3091
		[DispId(154)]
		WdLanguageID LanguageIDFarEast { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000C14 RID: 3092
		// (set) Token: 0x06000C15 RID: 3093
		[DispId(155)]
		WdLanguageID LanguageIDOther { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06000C16 RID: 3094
		[DispId(156)]
		Hyperlinks Hyperlinks { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06000C17 RID: 3095
		[DispId(302)]
		Columns Columns { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06000C18 RID: 3096
		[DispId(303)]
		Rows Rows { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06000C19 RID: 3097
		[DispId(306)]
		HeaderFooter HeaderFooter { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06000C1A RID: 3098
		[DispId(307)]
		bool IsEndOfRowMark { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000C1B RID: 3099
		[DispId(308)]
		int BookmarkID { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000C1C RID: 3100
		[DispId(309)]
		int PreviousBookmarkID { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06000C1D RID: 3101
		[DispId(262)]
		Find Find { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06000C1E RID: 3102
		[DispId(400)]
		Range Range { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06000C1F RID: 3103
		[DispId(401)]
		object Information { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06000C20 RID: 3104
		// (set) Token: 0x06000C21 RID: 3105
		[DispId(402)]
		WdSelectionFlags Flags { [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06000C22 RID: 3106
		[DispId(403)]
		bool Active { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06000C23 RID: 3107
		// (set) Token: 0x06000C24 RID: 3108
		[DispId(404)]
		bool StartIsActive { [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06000C25 RID: 3109
		[DispId(405)]
		bool IPAtEndOfLine { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06000C26 RID: 3110
		// (set) Token: 0x06000C27 RID: 3111
		[DispId(406)]
		bool ExtendMode { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06000C28 RID: 3112
		// (set) Token: 0x06000C29 RID: 3113
		[DispId(407)]
		bool ColumnSelectMode { [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06000C2A RID: 3114
		// (set) Token: 0x06000C2B RID: 3115
		[DispId(410)]
		WdTextOrientation Orientation { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06000C2C RID: 3116
		[DispId(411)]
		InlineShapes InlineShapes { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06000C2D RID: 3117
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06000C2E RID: 3118
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06000C2F RID: 3119
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06000C30 RID: 3120
		[DispId(1003)]
		Document Document { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06000C31 RID: 3121
		[DispId(1004)]
		ShapeRange ShapeRange { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C32 RID: 3122
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000C33 RID: 3123
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRange([In] int Start, [In] int End);

		// Token: 0x06000C34 RID: 3124
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Collapse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Direction);

		// Token: 0x06000C35 RID: 3125
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBefore([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000C36 RID: 3126
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAfter([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000C37 RID: 3127
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C38 RID: 3128
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C39 RID: 3129
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C3A RID: 3130
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C3B RID: 3131
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C3C RID: 3132
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C3D RID: 3133
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEnd([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C3E RID: 3134
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C3F RID: 3135
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C40 RID: 3136
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C41 RID: 3137
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C42 RID: 3138
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C43 RID: 3139
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C44 RID: 3140
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000C45 RID: 3141
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000C46 RID: 3142
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x06000C47 RID: 3143
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBreak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type);

		// Token: 0x06000C48 RID: 3144
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Attachment);

		// Token: 0x06000C49 RID: 3145
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InStory([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000C4A RID: 3146
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000C4B RID: 3147
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000C4C RID: 3148
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Expand([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit);

		// Token: 0x06000C4D RID: 3149
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraph();

		// Token: 0x06000C4E RID: 3150
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphAfter();

		// Token: 0x06000C4F RID: 3151
		[DispId(162)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTableOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x06000C50 RID: 3152
		[TypeLibFunc(64)]
		[DispId(163)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTimeOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth);

		// Token: 0x06000C51 RID: 3153
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unicode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bias);

		// Token: 0x06000C52 RID: 3154
		[TypeLibFunc(64)]
		[DispId(165)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference_2002([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition);

		// Token: 0x06000C53 RID: 3155
		[DispId(166)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaptionXP([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position);

		// Token: 0x06000C54 RID: 3156
		[DispId(167)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyAsPicture();

		// Token: 0x06000C55 RID: 3157
		[TypeLibFunc(64)]
		[DispId(168)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000C56 RID: 3158
		[DispId(169)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x06000C57 RID: 3159
		[DispId(170)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x06000C58 RID: 3160
		[DispId(171)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsEqual([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000C59 RID: 3161
		[DispId(172)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float Calculate();

		// Token: 0x06000C5A RID: 3162
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x06000C5B RID: 3163
		[DispId(174)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToNext([In] WdGoToItem What);

		// Token: 0x06000C5C RID: 3164
		[DispId(175)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToPrevious([In] WdGoToItem What);

		// Token: 0x06000C5D RID: 3165
		[DispId(176)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Placement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x06000C5E RID: 3166
		[DispId(177)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field PreviousField();

		// Token: 0x06000C5F RID: 3167
		[DispId(178)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field NextField();

		// Token: 0x06000C60 RID: 3168
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphBefore();

		// Token: 0x06000C61 RID: 3169
		[DispId(214)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCells([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x06000C62 RID: 3170
		[DispId(300)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Extend([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Character);

		// Token: 0x06000C63 RID: 3171
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink();

		// Token: 0x06000C64 RID: 3172
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveLeft([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C65 RID: 3173
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveRight([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C66 RID: 3174
		[DispId(502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUp([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C67 RID: 3175
		[DispId(503)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveDown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C68 RID: 3176
		[DispId(504)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int HomeKey([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C69 RID: 3177
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndKey([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000C6A RID: 3178
		[DispId(506)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EscapeKey();

		// Token: 0x06000C6B RID: 3179
		[DispId(507)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeText([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000C6C RID: 3180
		[DispId(509)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyFormat();

		// Token: 0x06000C6D RID: 3181
		[DispId(510)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteFormat();

		// Token: 0x06000C6E RID: 3182
		[DispId(512)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeParagraph();

		// Token: 0x06000C6F RID: 3183
		[DispId(513)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeBackspace();

		// Token: 0x06000C70 RID: 3184
		[DispId(514)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextSubdocument();

		// Token: 0x06000C71 RID: 3185
		[DispId(515)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousSubdocument();

		// Token: 0x06000C72 RID: 3186
		[DispId(516)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectColumn();

		// Token: 0x06000C73 RID: 3187
		[DispId(517)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentFont();

		// Token: 0x06000C74 RID: 3188
		[DispId(518)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentAlignment();

		// Token: 0x06000C75 RID: 3189
		[DispId(519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentSpacing();

		// Token: 0x06000C76 RID: 3190
		[DispId(520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentIndent();

		// Token: 0x06000C77 RID: 3191
		[DispId(521)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentTabs();

		// Token: 0x06000C78 RID: 3192
		[DispId(522)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentColor();

		// Token: 0x06000C79 RID: 3193
		[DispId(523)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateTextbox();

		// Token: 0x06000C7A RID: 3194
		[DispId(524)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WholeStory();

		// Token: 0x06000C7B RID: 3195
		[DispId(525)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectRow();

		// Token: 0x06000C7C RID: 3196
		[DispId(526)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SplitTable();

		// Token: 0x06000C7D RID: 3197
		[DispId(528)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRows([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000C7E RID: 3198
		[DispId(529)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumns();

		// Token: 0x06000C7F RID: 3199
		[DispId(530)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFormula([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberFormat);

		// Token: 0x06000C80 RID: 3200
		[DispId(531)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Revision NextRevision([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap);

		// Token: 0x06000C81 RID: 3201
		[DispId(532)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Revision PreviousRevision([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap);

		// Token: 0x06000C82 RID: 3202
		[DispId(533)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAsNestedTable();

		// Token: 0x06000C83 RID: 3203
		[DispId(534)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoTextEntry CreateAutoTextEntry([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string StyleName);

		// Token: 0x06000C84 RID: 3204
		[DispId(535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x06000C85 RID: 3205
		[DispId(536)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCell();

		// Token: 0x06000C86 RID: 3206
		[DispId(537)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRowsBelow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000C87 RID: 3207
		[DispId(538)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumnsRight();

		// Token: 0x06000C88 RID: 3208
		[DispId(539)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRowsAbove([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000C89 RID: 3209
		[DispId(600)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RtlRun();

		// Token: 0x06000C8A RID: 3210
		[DispId(601)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LtrRun();

		// Token: 0x06000C8B RID: 3211
		[DispId(602)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BoldRun();

		// Token: 0x06000C8C RID: 3212
		[DispId(603)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ItalicRun();

		// Token: 0x06000C8D RID: 3213
		[DispId(605)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RtlPara();

		// Token: 0x06000C8E RID: 3214
		[DispId(606)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LtrPara();

		// Token: 0x06000C8F RID: 3215
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTime([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CalendarType);

		// Token: 0x06000C90 RID: 3216
		[TypeLibFunc(64)]
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000C91 RID: 3217
		[DispId(457)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTable([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior);

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06000C92 RID: 3218
		// (set) Token: 0x06000C93 RID: 3219
		[DispId(1005)]
		int NoProofing { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06000C94 RID: 3220
		[DispId(1006)]
		Tables TopLevelTables { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06000C95 RID: 3221
		// (set) Token: 0x06000C96 RID: 3222
		[DispId(1007)]
		bool LanguageDetected { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06000C97 RID: 3223
		// (set) Token: 0x06000C98 RID: 3224
		[DispId(1008)]
		float FitTextWidth { [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C99 RID: 3225
		[DispId(1009)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFormatting();

		// Token: 0x06000C9A RID: 3226
		[DispId(1010)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAppendTable();

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06000C9B RID: 3227
		[DispId(1011)]
		HTMLDivisions HTMLDivisions { [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06000C9C RID: 3228
		[DispId(1015)]
		SmartTags SmartTags { [DispId(1015)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06000C9D RID: 3229
		[DispId(1021)]
		ShapeRange ChildShapeRange { [DispId(1021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06000C9E RID: 3230
		[DispId(1022)]
		bool HasChildShapeRange { [DispId(1022)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06000C9F RID: 3231
		[DispId(1024)]
		FootnoteOptions FootnoteOptions { [DispId(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06000CA0 RID: 3232
		[DispId(1025)]
		EndnoteOptions EndnoteOptions { [DispId(1025)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000CA1 RID: 3233
		[DispId(1012)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleCharacterCode();

		// Token: 0x06000CA2 RID: 3234
		[DispId(1013)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAndFormat([In] WdRecoveryType Type);

		// Token: 0x06000CA3 RID: 3235
		[DispId(1014)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteExcelTable([In] bool LinkedToExcel, [In] bool WordFormatting, [In] bool RTF);

		// Token: 0x06000CA4 RID: 3236
		[DispId(1019)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShrinkDiscontiguousSelection();

		// Token: 0x06000CA5 RID: 3237
		[DispId(1020)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertStyleSeparator();

		// Token: 0x06000CA6 RID: 3238
		[DispId(1023)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubFieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubFieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubFieldNumber3);

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06000CA7 RID: 3239
		[DispId(310)]
		XMLNodes XMLNodes { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06000CA8 RID: 3240
		[DispId(311)]
		XMLNode XMLParentNode { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06000CA9 RID: 3241
		[DispId(313)]
		Editors Editors { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06000CAA RID: 3242
		[DispId(314)]
		string XML { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06000CAB RID: 3243
		[DispId(315)]
		object EnhMetaFileBits { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000CAC RID: 3244
		[DispId(1027)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToEditableRange([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x06000CAD RID: 3245
		[DispId(1028)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertXML([MarshalAs(UnmanagedType.BStr)] [In] string XML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Transform);

		// Token: 0x06000CAE RID: 3246
		[DispId(417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaption([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeLabel);

		// Token: 0x06000CAF RID: 3247
		[DispId(418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparateNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparatorString);
	}
}
