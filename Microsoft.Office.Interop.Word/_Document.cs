using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C8 RID: 200
	[TypeLibType(4176)]
	[DefaultMember("Name")]
	[Guid("0002096B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Document
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600014A RID: 330
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600014B RID: 331
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600014C RID: 332
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600014D RID: 333
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600014E RID: 334
		[DispId(1000)]
		object BuiltInDocumentProperties { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600014F RID: 335
		[DispId(2)]
		object CustomDocumentProperties { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000150 RID: 336
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000151 RID: 337
		[DispId(4)]
		Bookmarks Bookmarks { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000152 RID: 338
		[DispId(6)]
		Tables Tables { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000153 RID: 339
		[DispId(7)]
		Footnotes Footnotes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000154 RID: 340
		[DispId(8)]
		Endnotes Endnotes { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000155 RID: 341
		[DispId(9)]
		Comments Comments { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000156 RID: 342
		[DispId(10)]
		WdDocumentType Type { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000157 RID: 343
		// (set) Token: 0x06000158 RID: 344
		[DispId(11)]
		bool AutoHyphenation { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000159 RID: 345
		// (set) Token: 0x0600015A RID: 346
		[DispId(12)]
		bool HyphenateCaps { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600015B RID: 347
		// (set) Token: 0x0600015C RID: 348
		[DispId(13)]
		int HyphenationZone { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600015D RID: 349
		// (set) Token: 0x0600015E RID: 350
		[DispId(14)]
		int ConsecutiveHyphensLimit { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600015F RID: 351
		[DispId(15)]
		Sections Sections { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000160 RID: 352
		[DispId(16)]
		Paragraphs Paragraphs { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000161 RID: 353
		[DispId(17)]
		Words Words { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000162 RID: 354
		[DispId(18)]
		Sentences Sentences { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000163 RID: 355
		[DispId(19)]
		Characters Characters { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000164 RID: 356
		[DispId(20)]
		Fields Fields { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000165 RID: 357
		[DispId(21)]
		FormFields FormFields { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000166 RID: 358
		[DispId(22)]
		Styles Styles { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000167 RID: 359
		[DispId(23)]
		Frames Frames { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000168 RID: 360
		[DispId(25)]
		TablesOfFigures TablesOfFigures { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000169 RID: 361
		[DispId(26)]
		Variables Variables { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600016A RID: 362
		[DispId(27)]
		MailMerge MailMerge { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600016B RID: 363
		[DispId(28)]
		Envelope Envelope { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600016C RID: 364
		[DispId(29)]
		string FullName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600016D RID: 365
		[DispId(30)]
		Revisions Revisions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600016E RID: 366
		[DispId(31)]
		TablesOfContents TablesOfContents { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600016F RID: 367
		[DispId(32)]
		TablesOfAuthorities TablesOfAuthorities { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000170 RID: 368
		// (set) Token: 0x06000171 RID: 369
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000172 RID: 370
		[DispId(34)]
		Windows Windows { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000173 RID: 371
		// (set) Token: 0x06000174 RID: 372
		[DispId(35)]
		bool HasRoutingSlip { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000175 RID: 373
		[DispId(36)]
		RoutingSlip RoutingSlip { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000176 RID: 374
		[DispId(37)]
		bool Routed { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000177 RID: 375
		[DispId(38)]
		TablesOfAuthoritiesCategories TablesOfAuthoritiesCategories { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000178 RID: 376
		[DispId(39)]
		Indexes Indexes { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000179 RID: 377
		// (set) Token: 0x0600017A RID: 378
		[DispId(40)]
		bool Saved { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600017B RID: 379
		[DispId(41)]
		Range Content { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600017C RID: 380
		[DispId(42)]
		Window ActiveWindow { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600017D RID: 381
		// (set) Token: 0x0600017E RID: 382
		[DispId(43)]
		WdDocumentKind Kind { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600017F RID: 383
		[DispId(44)]
		bool ReadOnly { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000180 RID: 384
		[DispId(45)]
		Subdocuments Subdocuments { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000181 RID: 385
		[DispId(46)]
		bool IsMasterDocument { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000182 RID: 386
		// (set) Token: 0x06000183 RID: 387
		[DispId(48)]
		float DefaultTabStop { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000184 RID: 388
		// (set) Token: 0x06000185 RID: 389
		[DispId(50)]
		bool EmbedTrueTypeFonts { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000186 RID: 390
		// (set) Token: 0x06000187 RID: 391
		[DispId(51)]
		bool SaveFormsData { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000188 RID: 392
		// (set) Token: 0x06000189 RID: 393
		[DispId(52)]
		bool ReadOnlyRecommended { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600018A RID: 394
		// (set) Token: 0x0600018B RID: 395
		[DispId(53)]
		bool SaveSubsetFonts { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600018C RID: 396
		// (set) Token: 0x0600018D RID: 397
		[DispId(55)]
		bool Compatibility { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600018E RID: 398
		[DispId(56)]
		StoryRanges StoryRanges { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600018F RID: 399
		[DispId(57)]
		CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000190 RID: 400
		[DispId(58)]
		bool IsSubdocument { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000191 RID: 401
		[DispId(59)]
		int SaveFormat { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000192 RID: 402
		[DispId(60)]
		WdProtectionType ProtectionType { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000193 RID: 403
		[DispId(61)]
		Hyperlinks Hyperlinks { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000194 RID: 404
		[DispId(62)]
		Shapes Shapes { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000195 RID: 405
		[DispId(63)]
		ListTemplates ListTemplates { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000196 RID: 406
		[DispId(64)]
		Lists Lists { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000197 RID: 407
		// (set) Token: 0x06000198 RID: 408
		[DispId(66)]
		bool UpdateStylesOnOpen { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000199 RID: 409
		// (set) Token: 0x0600019A RID: 410
		[DispId(67)]
		object AttachedTemplate { [DispId(67)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600019B RID: 411
		[DispId(68)]
		InlineShapes InlineShapes { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600019C RID: 412
		// (set) Token: 0x0600019D RID: 413
		[DispId(69)]
		Shape Background { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600019E RID: 414
		// (set) Token: 0x0600019F RID: 415
		[DispId(70)]
		bool GrammarChecked { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001A0 RID: 416
		// (set) Token: 0x060001A1 RID: 417
		[DispId(71)]
		bool SpellingChecked { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060001A2 RID: 418
		// (set) Token: 0x060001A3 RID: 419
		[DispId(72)]
		bool ShowGrammaticalErrors { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001A4 RID: 420
		// (set) Token: 0x060001A5 RID: 421
		[DispId(73)]
		bool ShowSpellingErrors { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060001A6 RID: 422
		[DispId(75)]
		Versions Versions { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060001A7 RID: 423
		// (set) Token: 0x060001A8 RID: 424
		[DispId(76)]
		bool ShowSummary { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060001A9 RID: 425
		// (set) Token: 0x060001AA RID: 426
		[DispId(77)]
		WdSummaryMode SummaryViewMode { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060001AB RID: 427
		// (set) Token: 0x060001AC RID: 428
		[DispId(78)]
		int SummaryLength { [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060001AD RID: 429
		// (set) Token: 0x060001AE RID: 430
		[DispId(79)]
		bool PrintFractionalWidths { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060001AF RID: 431
		// (set) Token: 0x060001B0 RID: 432
		[DispId(80)]
		bool PrintPostScriptOverText { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060001B1 RID: 433
		[DispId(82)]
		object Container { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060001B2 RID: 434
		// (set) Token: 0x060001B3 RID: 435
		[DispId(83)]
		bool PrintFormsData { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060001B4 RID: 436
		[DispId(84)]
		ListParagraphs ListParagraphs { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000107 RID: 263
		// (set) Token: 0x060001B5 RID: 437
		[DispId(85)]
		string Password { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000108 RID: 264
		// (set) Token: 0x060001B6 RID: 438
		[DispId(86)]
		string WritePassword { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060001B7 RID: 439
		[DispId(87)]
		bool HasPassword { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060001B8 RID: 440
		[DispId(88)]
		bool WriteReserved { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060001B9 RID: 441
		// (set) Token: 0x060001BA RID: 442
		[DispId(90)]
		string ActiveWritingStyle { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060001BB RID: 443
		// (set) Token: 0x060001BC RID: 444
		[DispId(92)]
		bool UserControl { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060001BD RID: 445
		// (set) Token: 0x060001BE RID: 446
		[DispId(93)]
		bool HasMailer { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060001BF RID: 447
		[DispId(94)]
		Mailer Mailer { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060001C0 RID: 448
		[DispId(96)]
		ReadabilityStatistics ReadabilityStatistics { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060001C1 RID: 449
		[DispId(97)]
		ProofreadingErrors GrammaticalErrors { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060001C2 RID: 450
		[DispId(98)]
		ProofreadingErrors SpellingErrors { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060001C3 RID: 451
		[DispId(99)]
		VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060001C4 RID: 452
		[DispId(100)]
		bool FormsDesign { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060001C5 RID: 453
		// (set) Token: 0x060001C6 RID: 454
		[DispId(-2147418112)]
		string _CodeName { [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060001C7 RID: 455
		[DispId(262)]
		string CodeName { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060001C8 RID: 456
		// (set) Token: 0x060001C9 RID: 457
		[DispId(300)]
		bool SnapToGrid { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060001CA RID: 458
		// (set) Token: 0x060001CB RID: 459
		[DispId(301)]
		bool SnapToShapes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060001CC RID: 460
		// (set) Token: 0x060001CD RID: 461
		[DispId(302)]
		float GridDistanceHorizontal { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060001CE RID: 462
		// (set) Token: 0x060001CF RID: 463
		[DispId(303)]
		float GridDistanceVertical { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060001D0 RID: 464
		// (set) Token: 0x060001D1 RID: 465
		[DispId(304)]
		float GridOriginHorizontal { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060001D2 RID: 466
		// (set) Token: 0x060001D3 RID: 467
		[DispId(305)]
		float GridOriginVertical { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060001D4 RID: 468
		// (set) Token: 0x060001D5 RID: 469
		[DispId(306)]
		int GridSpaceBetweenHorizontalLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060001D6 RID: 470
		// (set) Token: 0x060001D7 RID: 471
		[DispId(307)]
		int GridSpaceBetweenVerticalLines { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060001D8 RID: 472
		// (set) Token: 0x060001D9 RID: 473
		[DispId(308)]
		bool GridOriginFromMargin { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060001DA RID: 474
		// (set) Token: 0x060001DB RID: 475
		[DispId(309)]
		bool KerningByAlgorithm { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060001DC RID: 476
		// (set) Token: 0x060001DD RID: 477
		[DispId(310)]
		WdJustificationMode JustificationMode { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060001DE RID: 478
		// (set) Token: 0x060001DF RID: 479
		[DispId(311)]
		WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060001E0 RID: 480
		// (set) Token: 0x060001E1 RID: 481
		[DispId(312)]
		string NoLineBreakBefore { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060001E2 RID: 482
		// (set) Token: 0x060001E3 RID: 483
		[DispId(313)]
		string NoLineBreakAfter { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060001E4 RID: 484
		// (set) Token: 0x060001E5 RID: 485
		[DispId(314)]
		bool TrackRevisions { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060001E6 RID: 486
		// (set) Token: 0x060001E7 RID: 487
		[DispId(315)]
		bool PrintRevisions { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060001E8 RID: 488
		// (set) Token: 0x060001E9 RID: 489
		[DispId(316)]
		bool ShowRevisions { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001EA RID: 490
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x060001EB RID: 491
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter);

		// Token: 0x060001EC RID: 492
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Repaginate();

		// Token: 0x060001ED RID: 493
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitToPages();

		// Token: 0x060001EE RID: 494
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ManualHyphenation();

		// Token: 0x060001EF RID: 495
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060001F0 RID: 496
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DataForm();

		// Token: 0x060001F1 RID: 497
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Route();

		// Token: 0x060001F2 RID: 498
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x060001F3 RID: 499
		[DispId(109)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x060001F4 RID: 500
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMail();

		// Token: 0x060001F5 RID: 501
		[DispId(2000)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Range([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object End);

		// Token: 0x060001F6 RID: 502
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RunAutoMacro([In] WdAutoMacros Which);

		// Token: 0x060001F7 RID: 503
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060001F8 RID: 504
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview();

		// Token: 0x060001F9 RID: 505
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x060001FA RID: 506
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Undo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060001FB RID: 507
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Redo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060001FC RID: 508
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ComputeStatistics([In] WdStatistic Statistic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFootnotesAndEndnotes);

		// Token: 0x060001FD RID: 509
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MakeCompatibilityDefault();

		// Token: 0x060001FE RID: 510
		[DispId(120)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect2002([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060001FF RID: 511
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x06000200 RID: 512
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditionOptions([In] WdEditionType Type, [In] WdEditionOption Option, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x06000201 RID: 513
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RunLetterWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LetterContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WizardMode);

		// Token: 0x06000202 RID: 514
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LetterContent GetLetterContent();

		// Token: 0x06000203 RID: 515
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLetterContent([MarshalAs(UnmanagedType.Struct)] [In] ref object LetterContent);

		// Token: 0x06000204 RID: 516
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyStylesFromTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Template);

		// Token: 0x06000205 RID: 517
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStyles();

		// Token: 0x06000206 RID: 518
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckGrammar();

		// Token: 0x06000207 RID: 519
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06000208 RID: 520
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FollowHyperlink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x06000209 RID: 521
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x0600020A RID: 522
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reload();

		// Token: 0x0600020B RID: 523
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range AutoSummarize([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Length, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateProperties);

		// Token: 0x0600020C RID: 524
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x0600020D RID: 525
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x0600020E RID: 526
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x0600020F RID: 527
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Post();

		// Token: 0x06000210 RID: 528
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleFormsDesign();

		// Token: 0x06000211 RID: 529
		[DispId(145)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Compare2000([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000212 RID: 530
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSummaryProperties();

		// Token: 0x06000213 RID: 531
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetCrossReferenceItems([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType);

		// Token: 0x06000214 RID: 532
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat();

		// Token: 0x06000215 RID: 533
		[DispId(149)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ViewCode();

		// Token: 0x06000216 RID: 534
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ViewPropertyBrowser();

		// Token: 0x06000217 RID: 535
		[DispId(250)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ForwardMailer();

		// Token: 0x06000218 RID: 536
		[DispId(251)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reply();

		// Token: 0x06000219 RID: 537
		[DispId(252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyAll();

		// Token: 0x0600021A RID: 538
		[DispId(253)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Priority);

		// Token: 0x0600021B RID: 539
		[DispId(254)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UndoClear();

		// Token: 0x0600021C RID: 540
		[DispId(255)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresentIt();

		// Token: 0x0600021D RID: 541
		[DispId(256)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendFax([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject);

		// Token: 0x0600021E RID: 542
		[DispId(257)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge2000([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x0600021F RID: 543
		[DispId(258)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClosePrintPreview();

		// Token: 0x06000220 RID: 544
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckConsistency();

		// Token: 0x06000221 RID: 545
		[DispId(260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LetterContent CreateLetterContent([MarshalAs(UnmanagedType.BStr)] [In] string DateFormat, [In] bool IncludeHeaderFooter, [MarshalAs(UnmanagedType.BStr)] [In] string PageDesign, [In] WdLetterStyle LetterStyle, [In] bool Letterhead, [In] WdLetterheadLocation LetterheadLocation, [In] float LetterheadSize, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientName, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientAddress, [MarshalAs(UnmanagedType.BStr)] [In] string Salutation, [In] WdSalutationType SalutationType, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientReference, [MarshalAs(UnmanagedType.BStr)] [In] string MailingInstructions, [MarshalAs(UnmanagedType.BStr)] [In] string AttentionLine, [MarshalAs(UnmanagedType.BStr)] [In] string Subject, [MarshalAs(UnmanagedType.BStr)] [In] string CCList, [MarshalAs(UnmanagedType.BStr)] [In] string ReturnAddress, [MarshalAs(UnmanagedType.BStr)] [In] string SenderName, [MarshalAs(UnmanagedType.BStr)] [In] string Closing, [MarshalAs(UnmanagedType.BStr)] [In] string SenderCompany, [MarshalAs(UnmanagedType.BStr)] [In] string SenderJobTitle, [MarshalAs(UnmanagedType.BStr)] [In] string SenderInitials, [In] int EnclosureNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InfoBlock, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressShortForm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCity, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderReference);

		// Token: 0x06000222 RID: 546
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAllRevisions();

		// Token: 0x06000223 RID: 547
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAllRevisions();

		// Token: 0x06000224 RID: 548
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x06000225 RID: 549
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000226 RID: 550
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveTheme();

		// Token: 0x06000227 RID: 551
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WebPagePreview();

		// Token: 0x06000228 RID: 552
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000229 RID: 553
		[DispId(540)]
		string ActiveTheme { [DispId(540)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600022A RID: 554
		[DispId(541)]
		string ActiveThemeDisplayName { [DispId(541)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600022B RID: 555
		[DispId(319)]
		Email Email { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600022C RID: 556
		[DispId(320)]
		Scripts Scripts { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600022D RID: 557
		// (set) Token: 0x0600022E RID: 558
		[DispId(321)]
		bool LanguageDetected { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600022F RID: 559
		// (set) Token: 0x06000230 RID: 560
		[DispId(326)]
		WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000231 RID: 561
		[DispId(327)]
		Frameset Frameset { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000232 RID: 562
		// (set) Token: 0x06000233 RID: 563
		[DispId(328)]
		object ClickAndTypeParagraphStyle { [DispId(328)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000234 RID: 564
		[DispId(329)]
		HTMLProject HTMLProject { [DispId(329)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000235 RID: 565
		[DispId(330)]
		WebOptions WebOptions { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000236 RID: 566
		[DispId(332)]
		MsoEncoding OpenEncoding { [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000237 RID: 567
		// (set) Token: 0x06000238 RID: 568
		[DispId(333)]
		MsoEncoding SaveEncoding { [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000239 RID: 569
		// (set) Token: 0x0600023A RID: 570
		[DispId(334)]
		bool OptimizeForWord97 { [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600023B RID: 571
		[DispId(335)]
		bool VBASigned { [DispId(335)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600023C RID: 572
		[DispId(444)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x0600023D RID: 573
		[TypeLibFunc(64)]
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x0600023E RID: 574
		[DispId(447)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertVietDoc([In] int CodePageOrigin);

		// Token: 0x0600023F RID: 575
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000240 RID: 576
		[DispId(336)]
		MsoEnvelope MailEnvelope { [DispId(336)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000241 RID: 577
		// (set) Token: 0x06000242 RID: 578
		[DispId(337)]
		bool DisableFeatures { [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000243 RID: 579
		// (set) Token: 0x06000244 RID: 580
		[DispId(338)]
		bool DoNotEmbedSystemFonts { [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000245 RID: 581
		[DispId(339)]
		SignatureSet Signatures { [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000246 RID: 582
		// (set) Token: 0x06000247 RID: 583
		[DispId(340)]
		string DefaultTargetFrame { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000248 RID: 584
		[DispId(342)]
		HTMLDivisions HTMLDivisions { [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000249 RID: 585
		// (set) Token: 0x0600024A RID: 586
		[DispId(343)]
		WdDisableFeaturesIntroducedAfter DisableFeaturesIntroducedAfter { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600024B RID: 587
		// (set) Token: 0x0600024C RID: 588
		[DispId(344)]
		bool RemovePersonalInformation { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600024D RID: 589
		[DispId(346)]
		SmartTags SmartTags { [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600024E RID: 590
		[DispId(345)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Compare2002([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AuthorName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreAllComparisonWarnings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles);

		// Token: 0x0600024F RID: 591
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckIn([In] bool SaveChanges = true, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Comments, [In] bool MakePublic = false);

		// Token: 0x06000250 RID: 592
		[DispId(351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CanCheckin();

		// Token: 0x06000251 RID: 593
		[DispId(362)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MergeTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFormattingFrom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles);

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000252 RID: 594
		// (set) Token: 0x06000253 RID: 595
		[DispId(347)]
		bool EmbedSmartTags { [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000254 RID: 596
		// (set) Token: 0x06000255 RID: 597
		[DispId(348)]
		bool SmartTagsAsXMLProps { [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000256 RID: 598
		// (set) Token: 0x06000257 RID: 599
		[DispId(357)]
		MsoEncoding TextEncoding { [DispId(357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000258 RID: 600
		// (set) Token: 0x06000259 RID: 601
		[DispId(358)]
		WdLineEndingType TextLineEnding { [DispId(358)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(358)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600025A RID: 602
		[DispId(353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendForReview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeAttachment);

		// Token: 0x0600025B RID: 603
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyWithChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage);

		// Token: 0x0600025C RID: 604
		[DispId(356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndReview();

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600025D RID: 605
		[DispId(360)]
		StyleSheets StyleSheets { [DispId(360)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600025E RID: 606
		[DispId(365)]
		object DefaultTableStyle { [DispId(365)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600025F RID: 607
		[DispId(367)]
		string PasswordEncryptionProvider { [DispId(367)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000260 RID: 608
		[DispId(368)]
		string PasswordEncryptionAlgorithm { [DispId(368)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000261 RID: 609
		[DispId(369)]
		int PasswordEncryptionKeyLength { [DispId(369)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000262 RID: 610
		[DispId(370)]
		bool PasswordEncryptionFileProperties { [DispId(370)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000263 RID: 611
		[DispId(361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPasswordEncryptionOptions([MarshalAs(UnmanagedType.BStr)] [In] string PasswordEncryptionProvider, [MarshalAs(UnmanagedType.BStr)] [In] string PasswordEncryptionAlgorithm, [In] int PasswordEncryptionKeyLength, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordEncryptionFileProperties);

		// Token: 0x06000264 RID: 612
		[DispId(363)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecheckSmartTags();

		// Token: 0x06000265 RID: 613
		[DispId(364)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveSmartTags();

		// Token: 0x06000266 RID: 614
		[DispId(366)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDefaultTableStyle([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [In] bool SetInTemplate);

		// Token: 0x06000267 RID: 615
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAllComments();

		// Token: 0x06000268 RID: 616
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAllRevisionsShown();

		// Token: 0x06000269 RID: 617
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAllRevisionsShown();

		// Token: 0x0600026A RID: 618
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAllCommentsShown();

		// Token: 0x0600026B RID: 619
		[DispId(375)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetFormFields();

		// Token: 0x0600026C RID: 620
		[DispId(376)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertLineBreaks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AllowSubstitutions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LineEnding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddBiDiMarks);

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600026D RID: 621
		// (set) Token: 0x0600026E RID: 622
		[DispId(377)]
		bool EmbedLinguisticData { [DispId(377)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(377)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600026F RID: 623
		// (set) Token: 0x06000270 RID: 624
		[DispId(448)]
		bool FormattingShowFont { [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000271 RID: 625
		// (set) Token: 0x06000272 RID: 626
		[DispId(449)]
		bool FormattingShowClear { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000273 RID: 627
		// (set) Token: 0x06000274 RID: 628
		[DispId(450)]
		bool FormattingShowParagraph { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000275 RID: 629
		// (set) Token: 0x06000276 RID: 630
		[DispId(451)]
		bool FormattingShowNumbering { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000277 RID: 631
		// (set) Token: 0x06000278 RID: 632
		[DispId(452)]
		WdShowFilter FormattingShowFilter { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000279 RID: 633
		[DispId(378)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckNewSmartTags();

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600027A RID: 634
		[DispId(453)]
		Permission Permission { [DispId(453)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600027B RID: 635
		[DispId(460)]
		XMLNodes XMLNodes { [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600027C RID: 636
		[DispId(461)]
		XMLSchemaReferences XMLSchemaReferences { [DispId(461)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600027D RID: 637
		[DispId(462)]
		SmartDocument SmartDocument { [DispId(462)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600027E RID: 638
		[DispId(463)]
		SharedWorkspace SharedWorkspace { [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600027F RID: 639
		[DispId(466)]
		Sync Sync { [DispId(466)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000280 RID: 640
		// (set) Token: 0x06000281 RID: 641
		[DispId(471)]
		bool EnforceStyle { [DispId(471)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(471)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000282 RID: 642
		// (set) Token: 0x06000283 RID: 643
		[DispId(472)]
		bool AutoFormatOverride { [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000284 RID: 644
		// (set) Token: 0x06000285 RID: 645
		[DispId(473)]
		bool XMLSaveDataOnly { [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000286 RID: 646
		// (set) Token: 0x06000287 RID: 647
		[DispId(477)]
		bool XMLHideNamespaces { [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000288 RID: 648
		// (set) Token: 0x06000289 RID: 649
		[DispId(478)]
		bool XMLShowAdvancedErrors { [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600028A RID: 650
		// (set) Token: 0x0600028B RID: 651
		[DispId(474)]
		bool XMLUseXSLTWhenSaving { [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600028C RID: 652
		// (set) Token: 0x0600028D RID: 653
		[DispId(475)]
		string XMLSaveThroughXSLT { [DispId(475)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(475)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600028E RID: 654
		[DispId(476)]
		DocumentLibraryVersions DocumentLibraryVersions { [DispId(476)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600028F RID: 655
		// (set) Token: 0x06000290 RID: 656
		[DispId(481)]
		bool ReadingModeLayoutFrozen { [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000291 RID: 657
		// (set) Token: 0x06000292 RID: 658
		[DispId(484)]
		bool RemoveDateAndTime { [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000293 RID: 659
		[DispId(464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendFaxOverInternet([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage);

		// Token: 0x06000294 RID: 660
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TransformDocument([MarshalAs(UnmanagedType.BStr)] [In] string Path, [In] bool DataOnly = true);

		// Token: 0x06000295 RID: 661
		[DispId(467)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseIRM, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnforceStyleLock);

		// Token: 0x06000296 RID: 662
		[DispId(468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAllEditableRanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x06000297 RID: 663
		[DispId(469)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAllEditableRanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x06000298 RID: 664
		[DispId(479)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAllInkAnnotations();

		// Token: 0x06000299 RID: 665
		[DispId(482)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddDocumentWorkspaceHeader([In] bool RichFormat, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string ID);

		// Token: 0x0600029A RID: 666
		[TypeLibFunc(64)]
		[DispId(483)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveDocumentWorkspaceHeader([MarshalAs(UnmanagedType.BStr)] [In] string ID);

		// Token: 0x0600029B RID: 667
		[DispId(485)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Compare([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AuthorName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreAllComparisonWarnings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RemovePersonalInformation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RemoveDateAndTime);

		// Token: 0x0600029C RID: 668
		[DispId(487)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveLockedStyles();

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600029D RID: 669
		[DispId(486)]
		XMLChildNodeSuggestions ChildNodeSuggestions { [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600029E RID: 670
		[DispId(488)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x0600029F RID: 671
		[DispId(489)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002A0 RID: 672
		[DispId(490)]
		XMLNodes XMLSchemaViolations { [DispId(490)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002A1 RID: 673
		// (set) Token: 0x060002A2 RID: 674
		[DispId(491)]
		int ReadingLayoutSizeX { [DispId(491)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(491)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002A3 RID: 675
		// (set) Token: 0x060002A4 RID: 676
		[DispId(492)]
		int ReadingLayoutSizeY { [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
