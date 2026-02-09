using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D8 RID: 216
	[TypeLibType(4288)]
	[Guid("000209B0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Find
	{
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000483 RID: 1155
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000484 RID: 1156
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000485 RID: 1157
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000486 RID: 1158
		// (set) Token: 0x06000487 RID: 1159
		[DispId(10)]
		bool Forward { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000488 RID: 1160
		// (set) Token: 0x06000489 RID: 1161
		[DispId(11)]
		Font Font { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600048A RID: 1162
		[DispId(12)]
		bool Found { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600048B RID: 1163
		// (set) Token: 0x0600048C RID: 1164
		[DispId(13)]
		bool MatchAllWordForms { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600048D RID: 1165
		// (set) Token: 0x0600048E RID: 1166
		[DispId(14)]
		bool MatchCase { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600048F RID: 1167
		// (set) Token: 0x06000490 RID: 1168
		[DispId(15)]
		bool MatchWildcards { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000491 RID: 1169
		// (set) Token: 0x06000492 RID: 1170
		[DispId(16)]
		bool MatchSoundsLike { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000493 RID: 1171
		// (set) Token: 0x06000494 RID: 1172
		[DispId(17)]
		bool MatchWholeWord { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000495 RID: 1173
		// (set) Token: 0x06000496 RID: 1174
		[DispId(40)]
		bool MatchFuzzy { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000497 RID: 1175
		// (set) Token: 0x06000498 RID: 1176
		[DispId(41)]
		bool MatchByte { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000499 RID: 1177
		// (set) Token: 0x0600049A RID: 1178
		[DispId(18)]
		ParagraphFormat ParagraphFormat { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600049B RID: 1179
		// (set) Token: 0x0600049C RID: 1180
		[DispId(19)]
		object Style { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600049D RID: 1181
		// (set) Token: 0x0600049E RID: 1182
		[DispId(22)]
		string Text { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600049F RID: 1183
		// (set) Token: 0x060004A0 RID: 1184
		[DispId(23)]
		WdLanguageID LanguageID { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060004A1 RID: 1185
		// (set) Token: 0x060004A2 RID: 1186
		[DispId(24)]
		int Highlight { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060004A3 RID: 1187
		[DispId(25)]
		Replacement Replacement { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060004A4 RID: 1188
		[DispId(26)]
		Frame Frame { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060004A5 RID: 1189
		// (set) Token: 0x060004A6 RID: 1190
		[DispId(27)]
		WdFindWrap Wrap { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060004A7 RID: 1191
		// (set) Token: 0x060004A8 RID: 1192
		[DispId(28)]
		bool Format { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060004A9 RID: 1193
		// (set) Token: 0x060004AA RID: 1194
		[DispId(29)]
		WdLanguageID LanguageIDFarEast { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060004AB RID: 1195
		// (set) Token: 0x060004AC RID: 1196
		[DispId(60)]
		WdLanguageID LanguageIDOther { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060004AD RID: 1197
		// (set) Token: 0x060004AE RID: 1198
		[DispId(61)]
		bool CorrectHangulEndings { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004AF RID: 1199
		[DispId(30)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ExecuteOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReplaceWith, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x060004B0 RID: 1200
		[DispId(31)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFormatting();

		// Token: 0x060004B1 RID: 1201
		[DispId(32)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAllFuzzyOptions();

		// Token: 0x060004B2 RID: 1202
		[DispId(33)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAllFuzzyOptions();

		// Token: 0x060004B3 RID: 1203
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Execute([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReplaceWith, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAlefHamza, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchControl);

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060004B4 RID: 1204
		// (set) Token: 0x060004B5 RID: 1205
		[DispId(34)]
		int NoProofing { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060004B6 RID: 1206
		// (set) Token: 0x060004B7 RID: 1207
		[DispId(100)]
		bool MatchKashida { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060004B8 RID: 1208
		// (set) Token: 0x060004B9 RID: 1209
		[DispId(101)]
		bool MatchDiacritics { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060004BA RID: 1210
		// (set) Token: 0x060004BB RID: 1211
		[DispId(102)]
		bool MatchAlefHamza { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060004BC RID: 1212
		// (set) Token: 0x060004BD RID: 1213
		[DispId(103)]
		bool MatchControl { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
