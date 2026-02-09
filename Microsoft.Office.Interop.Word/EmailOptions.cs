using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000213 RID: 531
	[Guid("000209DB-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EmailOptions
	{
		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060018CF RID: 6351
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060018D0 RID: 6352
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x060018D1 RID: 6353
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x060018D2 RID: 6354
		// (set) Token: 0x060018D3 RID: 6355
		[DispId(103)]
		bool UseThemeStyle { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x060018D4 RID: 6356
		// (set) Token: 0x060018D5 RID: 6357
		[DispId(106)]
		string MarkCommentsWith { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x060018D6 RID: 6358
		// (set) Token: 0x060018D7 RID: 6359
		[DispId(107)]
		bool MarkComments { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x060018D8 RID: 6360
		[DispId(108)]
		EmailSignature EmailSignature { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060018D9 RID: 6361
		[DispId(109)]
		Style ComposeStyle { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x060018DA RID: 6362
		[DispId(110)]
		Style ReplyStyle { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x060018DB RID: 6363
		// (set) Token: 0x060018DC RID: 6364
		[DispId(114)]
		string ThemeName { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x060018DD RID: 6365
		[DispId(111)]
		bool Dummy1 { [DispId(111)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x060018DE RID: 6366
		[DispId(112)]
		bool Dummy2 { [TypeLibFunc(64)] [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060018DF RID: 6367
		[DispId(113)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy3();

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x060018E0 RID: 6368
		// (set) Token: 0x060018E1 RID: 6369
		[DispId(116)]
		bool NewColorOnReply { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x060018E2 RID: 6370
		[DispId(117)]
		Style PlainTextStyle { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x060018E3 RID: 6371
		// (set) Token: 0x060018E4 RID: 6372
		[DispId(118)]
		bool UseThemeStyleOnReply { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x060018E5 RID: 6373
		// (set) Token: 0x060018E6 RID: 6374
		[DispId(260)]
		bool AutoFormatAsYouTypeApplyHeadings { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x060018E7 RID: 6375
		// (set) Token: 0x060018E8 RID: 6376
		[DispId(261)]
		bool AutoFormatAsYouTypeApplyBorders { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x060018E9 RID: 6377
		// (set) Token: 0x060018EA RID: 6378
		[DispId(262)]
		bool AutoFormatAsYouTypeApplyBulletedLists { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x060018EB RID: 6379
		// (set) Token: 0x060018EC RID: 6380
		[DispId(263)]
		bool AutoFormatAsYouTypeApplyNumberedLists { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x060018ED RID: 6381
		// (set) Token: 0x060018EE RID: 6382
		[DispId(264)]
		bool AutoFormatAsYouTypeReplaceQuotes { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x060018EF RID: 6383
		// (set) Token: 0x060018F0 RID: 6384
		[DispId(265)]
		bool AutoFormatAsYouTypeReplaceSymbols { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x060018F1 RID: 6385
		// (set) Token: 0x060018F2 RID: 6386
		[DispId(266)]
		bool AutoFormatAsYouTypeReplaceOrdinals { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x060018F3 RID: 6387
		// (set) Token: 0x060018F4 RID: 6388
		[DispId(267)]
		bool AutoFormatAsYouTypeReplaceFractions { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x060018F5 RID: 6389
		// (set) Token: 0x060018F6 RID: 6390
		[DispId(268)]
		bool AutoFormatAsYouTypeReplacePlainTextEmphasis { [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x060018F7 RID: 6391
		// (set) Token: 0x060018F8 RID: 6392
		[DispId(269)]
		bool AutoFormatAsYouTypeFormatListItemBeginning { [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x060018F9 RID: 6393
		// (set) Token: 0x060018FA RID: 6394
		[DispId(270)]
		bool AutoFormatAsYouTypeDefineStyles { [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x060018FB RID: 6395
		// (set) Token: 0x060018FC RID: 6396
		[DispId(272)]
		bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x060018FD RID: 6397
		// (set) Token: 0x060018FE RID: 6398
		[DispId(290)]
		bool AutoFormatAsYouTypeApplyTables { [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x060018FF RID: 6399
		// (set) Token: 0x06001900 RID: 6400
		[DispId(297)]
		bool AutoFormatAsYouTypeApplyFirstIndents { [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06001901 RID: 6401
		// (set) Token: 0x06001902 RID: 6402
		[DispId(298)]
		bool AutoFormatAsYouTypeApplyDates { [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06001903 RID: 6403
		// (set) Token: 0x06001904 RID: 6404
		[DispId(299)]
		bool AutoFormatAsYouTypeApplyClosings { [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06001905 RID: 6405
		// (set) Token: 0x06001906 RID: 6406
		[DispId(300)]
		bool AutoFormatAsYouTypeMatchParentheses { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06001907 RID: 6407
		// (set) Token: 0x06001908 RID: 6408
		[DispId(301)]
		bool AutoFormatAsYouTypeReplaceFarEastDashes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06001909 RID: 6409
		// (set) Token: 0x0600190A RID: 6410
		[DispId(302)]
		bool AutoFormatAsYouTypeDeleteAutoSpaces { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x0600190B RID: 6411
		// (set) Token: 0x0600190C RID: 6412
		[DispId(303)]
		bool AutoFormatAsYouTypeInsertClosings { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x0600190D RID: 6413
		// (set) Token: 0x0600190E RID: 6414
		[DispId(304)]
		bool AutoFormatAsYouTypeAutoLetterWizard { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x0600190F RID: 6415
		// (set) Token: 0x06001910 RID: 6416
		[DispId(305)]
		bool AutoFormatAsYouTypeInsertOvers { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06001911 RID: 6417
		// (set) Token: 0x06001912 RID: 6418
		[DispId(306)]
		bool RelyOnCSS { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06001913 RID: 6419
		// (set) Token: 0x06001914 RID: 6420
		[DispId(307)]
		WdEmailHTMLFidelity HTMLFidelity { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06001915 RID: 6421
		// (set) Token: 0x06001916 RID: 6422
		[DispId(308)]
		bool EmbedSmartTag { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06001917 RID: 6423
		// (set) Token: 0x06001918 RID: 6424
		[DispId(309)]
		bool TabIndentKey { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
