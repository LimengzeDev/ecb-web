using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000168 RID: 360
	[TypeLibType(4288)]
	[Guid("000209B7-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Options
	{
		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06001096 RID: 4246
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06001097 RID: 4247
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001098 RID: 4248
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001099 RID: 4249
		// (set) Token: 0x0600109A RID: 4250
		[DispId(1)]
		bool AllowAccentedUppercase { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x0600109B RID: 4251
		// (set) Token: 0x0600109C RID: 4252
		[DispId(17)]
		bool WPHelp { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x0600109D RID: 4253
		// (set) Token: 0x0600109E RID: 4254
		[DispId(18)]
		bool WPDocNavKeys { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x0600109F RID: 4255
		// (set) Token: 0x060010A0 RID: 4256
		[DispId(19)]
		bool Pagination { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060010A1 RID: 4257
		// (set) Token: 0x060010A2 RID: 4258
		[DispId(20)]
		bool BlueScreen { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060010A3 RID: 4259
		// (set) Token: 0x060010A4 RID: 4260
		[DispId(21)]
		bool EnableSound { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060010A5 RID: 4261
		// (set) Token: 0x060010A6 RID: 4262
		[DispId(22)]
		bool ConfirmConversions { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060010A7 RID: 4263
		// (set) Token: 0x060010A8 RID: 4264
		[DispId(23)]
		bool UpdateLinksAtOpen { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060010A9 RID: 4265
		// (set) Token: 0x060010AA RID: 4266
		[DispId(24)]
		bool SendMailAttach { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060010AB RID: 4267
		// (set) Token: 0x060010AC RID: 4268
		[DispId(26)]
		WdMeasurementUnits MeasurementUnit { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060010AD RID: 4269
		// (set) Token: 0x060010AE RID: 4270
		[DispId(27)]
		int ButtonFieldClicks { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060010AF RID: 4271
		// (set) Token: 0x060010B0 RID: 4272
		[DispId(28)]
		bool ShortMenuNames { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060010B1 RID: 4273
		// (set) Token: 0x060010B2 RID: 4274
		[DispId(29)]
		bool RTFInClipboard { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060010B3 RID: 4275
		// (set) Token: 0x060010B4 RID: 4276
		[DispId(30)]
		bool UpdateFieldsAtPrint { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060010B5 RID: 4277
		// (set) Token: 0x060010B6 RID: 4278
		[DispId(31)]
		bool PrintProperties { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060010B7 RID: 4279
		// (set) Token: 0x060010B8 RID: 4280
		[DispId(32)]
		bool PrintFieldCodes { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060010B9 RID: 4281
		// (set) Token: 0x060010BA RID: 4282
		[DispId(33)]
		bool PrintComments { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060010BB RID: 4283
		// (set) Token: 0x060010BC RID: 4284
		[DispId(34)]
		bool PrintHiddenText { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060010BD RID: 4285
		[DispId(35)]
		bool EnvelopeFeederInstalled { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060010BE RID: 4286
		// (set) Token: 0x060010BF RID: 4287
		[DispId(36)]
		bool UpdateLinksAtPrint { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060010C0 RID: 4288
		// (set) Token: 0x060010C1 RID: 4289
		[DispId(37)]
		bool PrintBackground { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060010C2 RID: 4290
		// (set) Token: 0x060010C3 RID: 4291
		[DispId(38)]
		bool PrintDrawingObjects { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060010C4 RID: 4292
		// (set) Token: 0x060010C5 RID: 4293
		[DispId(39)]
		string DefaultTray { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060010C6 RID: 4294
		// (set) Token: 0x060010C7 RID: 4295
		[DispId(40)]
		int DefaultTrayID { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060010C8 RID: 4296
		// (set) Token: 0x060010C9 RID: 4297
		[DispId(41)]
		bool CreateBackup { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060010CA RID: 4298
		// (set) Token: 0x060010CB RID: 4299
		[DispId(42)]
		bool AllowFastSave { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060010CC RID: 4300
		// (set) Token: 0x060010CD RID: 4301
		[DispId(43)]
		bool SavePropertiesPrompt { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060010CE RID: 4302
		// (set) Token: 0x060010CF RID: 4303
		[DispId(44)]
		bool SaveNormalPrompt { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060010D0 RID: 4304
		// (set) Token: 0x060010D1 RID: 4305
		[DispId(45)]
		int SaveInterval { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060010D2 RID: 4306
		// (set) Token: 0x060010D3 RID: 4307
		[DispId(46)]
		bool BackgroundSave { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060010D4 RID: 4308
		// (set) Token: 0x060010D5 RID: 4309
		[DispId(57)]
		WdInsertedTextMark InsertedTextMark { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060010D6 RID: 4310
		// (set) Token: 0x060010D7 RID: 4311
		[DispId(58)]
		WdDeletedTextMark DeletedTextMark { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060010D8 RID: 4312
		// (set) Token: 0x060010D9 RID: 4313
		[DispId(59)]
		WdRevisedLinesMark RevisedLinesMark { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x060010DA RID: 4314
		// (set) Token: 0x060010DB RID: 4315
		[DispId(60)]
		WdColorIndex InsertedTextColor { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x060010DC RID: 4316
		// (set) Token: 0x060010DD RID: 4317
		[DispId(61)]
		WdColorIndex DeletedTextColor { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060010DE RID: 4318
		// (set) Token: 0x060010DF RID: 4319
		[DispId(62)]
		WdColorIndex RevisedLinesColor { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060010E0 RID: 4320
		// (set) Token: 0x060010E1 RID: 4321
		[DispId(65)]
		string DefaultFilePath { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060010E2 RID: 4322
		// (set) Token: 0x060010E3 RID: 4323
		[DispId(66)]
		bool Overtype { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x060010E4 RID: 4324
		// (set) Token: 0x060010E5 RID: 4325
		[DispId(67)]
		bool ReplaceSelection { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x060010E6 RID: 4326
		// (set) Token: 0x060010E7 RID: 4327
		[DispId(68)]
		bool AllowDragAndDrop { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x060010E8 RID: 4328
		// (set) Token: 0x060010E9 RID: 4329
		[DispId(69)]
		bool AutoWordSelection { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x060010EA RID: 4330
		// (set) Token: 0x060010EB RID: 4331
		[DispId(70)]
		bool INSKeyForPaste { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060010EC RID: 4332
		// (set) Token: 0x060010ED RID: 4333
		[DispId(71)]
		bool SmartCutPaste { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060010EE RID: 4334
		// (set) Token: 0x060010EF RID: 4335
		[DispId(72)]
		bool TabIndentKey { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060010F0 RID: 4336
		// (set) Token: 0x060010F1 RID: 4337
		[DispId(73)]
		string PictureEditor { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x060010F2 RID: 4338
		// (set) Token: 0x060010F3 RID: 4339
		[DispId(74)]
		bool AnimateScreenMovements { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x060010F4 RID: 4340
		// (set) Token: 0x060010F5 RID: 4341
		[DispId(75)]
		bool VirusProtection { [DispId(75)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x060010F6 RID: 4342
		// (set) Token: 0x060010F7 RID: 4343
		[DispId(76)]
		WdRevisedPropertiesMark RevisedPropertiesMark { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x060010F8 RID: 4344
		// (set) Token: 0x060010F9 RID: 4345
		[DispId(77)]
		WdColorIndex RevisedPropertiesColor { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x060010FA RID: 4346
		// (set) Token: 0x060010FB RID: 4347
		[DispId(79)]
		bool SnapToGrid { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x060010FC RID: 4348
		// (set) Token: 0x060010FD RID: 4349
		[DispId(80)]
		bool SnapToShapes { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x060010FE RID: 4350
		// (set) Token: 0x060010FF RID: 4351
		[DispId(81)]
		float GridDistanceHorizontal { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001100 RID: 4352
		// (set) Token: 0x06001101 RID: 4353
		[DispId(82)]
		float GridDistanceVertical { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001102 RID: 4354
		// (set) Token: 0x06001103 RID: 4355
		[DispId(83)]
		float GridOriginHorizontal { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001104 RID: 4356
		// (set) Token: 0x06001105 RID: 4357
		[DispId(84)]
		float GridOriginVertical { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001106 RID: 4358
		// (set) Token: 0x06001107 RID: 4359
		[DispId(86)]
		bool InlineConversion { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001108 RID: 4360
		// (set) Token: 0x06001109 RID: 4361
		[DispId(87)]
		bool IMEAutomaticControl { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x0600110A RID: 4362
		// (set) Token: 0x0600110B RID: 4363
		[DispId(250)]
		bool AutoFormatApplyHeadings { [DispId(250)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(250)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x0600110C RID: 4364
		// (set) Token: 0x0600110D RID: 4365
		[DispId(251)]
		bool AutoFormatApplyLists { [DispId(251)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(251)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x0600110E RID: 4366
		// (set) Token: 0x0600110F RID: 4367
		[DispId(252)]
		bool AutoFormatApplyBulletedLists { [DispId(252)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(252)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001110 RID: 4368
		// (set) Token: 0x06001111 RID: 4369
		[DispId(253)]
		bool AutoFormatApplyOtherParas { [DispId(253)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(253)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001112 RID: 4370
		// (set) Token: 0x06001113 RID: 4371
		[DispId(254)]
		bool AutoFormatReplaceQuotes { [DispId(254)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(254)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001114 RID: 4372
		// (set) Token: 0x06001115 RID: 4373
		[DispId(255)]
		bool AutoFormatReplaceSymbols { [DispId(255)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(255)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001116 RID: 4374
		// (set) Token: 0x06001117 RID: 4375
		[DispId(256)]
		bool AutoFormatReplaceOrdinals { [DispId(256)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(256)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001118 RID: 4376
		// (set) Token: 0x06001119 RID: 4377
		[DispId(257)]
		bool AutoFormatReplaceFractions { [DispId(257)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(257)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x0600111A RID: 4378
		// (set) Token: 0x0600111B RID: 4379
		[DispId(258)]
		bool AutoFormatReplacePlainTextEmphasis { [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x0600111C RID: 4380
		// (set) Token: 0x0600111D RID: 4381
		[DispId(259)]
		bool AutoFormatPreserveStyles { [DispId(259)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(259)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x0600111E RID: 4382
		// (set) Token: 0x0600111F RID: 4383
		[DispId(260)]
		bool AutoFormatAsYouTypeApplyHeadings { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001120 RID: 4384
		// (set) Token: 0x06001121 RID: 4385
		[DispId(261)]
		bool AutoFormatAsYouTypeApplyBorders { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001122 RID: 4386
		// (set) Token: 0x06001123 RID: 4387
		[DispId(262)]
		bool AutoFormatAsYouTypeApplyBulletedLists { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06001124 RID: 4388
		// (set) Token: 0x06001125 RID: 4389
		[DispId(263)]
		bool AutoFormatAsYouTypeApplyNumberedLists { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06001126 RID: 4390
		// (set) Token: 0x06001127 RID: 4391
		[DispId(264)]
		bool AutoFormatAsYouTypeReplaceQuotes { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06001128 RID: 4392
		// (set) Token: 0x06001129 RID: 4393
		[DispId(265)]
		bool AutoFormatAsYouTypeReplaceSymbols { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x0600112A RID: 4394
		// (set) Token: 0x0600112B RID: 4395
		[DispId(266)]
		bool AutoFormatAsYouTypeReplaceOrdinals { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x0600112C RID: 4396
		// (set) Token: 0x0600112D RID: 4397
		[DispId(267)]
		bool AutoFormatAsYouTypeReplaceFractions { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x0600112E RID: 4398
		// (set) Token: 0x0600112F RID: 4399
		[DispId(268)]
		bool AutoFormatAsYouTypeReplacePlainTextEmphasis { [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001130 RID: 4400
		// (set) Token: 0x06001131 RID: 4401
		[DispId(269)]
		bool AutoFormatAsYouTypeFormatListItemBeginning { [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001132 RID: 4402
		// (set) Token: 0x06001133 RID: 4403
		[DispId(270)]
		bool AutoFormatAsYouTypeDefineStyles { [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06001134 RID: 4404
		// (set) Token: 0x06001135 RID: 4405
		[DispId(271)]
		bool AutoFormatPlainTextWordMail { [DispId(271)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(271)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06001136 RID: 4406
		// (set) Token: 0x06001137 RID: 4407
		[DispId(272)]
		bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001138 RID: 4408
		// (set) Token: 0x06001139 RID: 4409
		[DispId(273)]
		bool AutoFormatReplaceHyperlinks { [DispId(273)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(273)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x0600113A RID: 4410
		// (set) Token: 0x0600113B RID: 4411
		[DispId(274)]
		WdColorIndex DefaultHighlightColorIndex { [DispId(274)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(274)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x0600113C RID: 4412
		// (set) Token: 0x0600113D RID: 4413
		[DispId(275)]
		WdLineStyle DefaultBorderLineStyle { [DispId(275)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(275)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x0600113E RID: 4414
		// (set) Token: 0x0600113F RID: 4415
		[DispId(276)]
		bool CheckSpellingAsYouType { [DispId(276)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(276)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001140 RID: 4416
		// (set) Token: 0x06001141 RID: 4417
		[DispId(277)]
		bool CheckGrammarAsYouType { [DispId(277)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(277)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06001142 RID: 4418
		// (set) Token: 0x06001143 RID: 4419
		[DispId(278)]
		bool IgnoreInternetAndFileAddresses { [DispId(278)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(278)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06001144 RID: 4420
		// (set) Token: 0x06001145 RID: 4421
		[DispId(279)]
		bool ShowReadabilityStatistics { [DispId(279)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(279)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06001146 RID: 4422
		// (set) Token: 0x06001147 RID: 4423
		[DispId(280)]
		bool IgnoreUppercase { [DispId(280)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(280)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06001148 RID: 4424
		// (set) Token: 0x06001149 RID: 4425
		[DispId(281)]
		bool IgnoreMixedDigits { [DispId(281)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(281)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x0600114A RID: 4426
		// (set) Token: 0x0600114B RID: 4427
		[DispId(282)]
		bool SuggestFromMainDictionaryOnly { [DispId(282)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(282)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x0600114C RID: 4428
		// (set) Token: 0x0600114D RID: 4429
		[DispId(283)]
		bool SuggestSpellingCorrections { [DispId(283)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(283)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x0600114E RID: 4430
		// (set) Token: 0x0600114F RID: 4431
		[DispId(284)]
		WdLineWidth DefaultBorderLineWidth { [DispId(284)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(284)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001150 RID: 4432
		// (set) Token: 0x06001151 RID: 4433
		[DispId(285)]
		bool CheckGrammarWithSpelling { [DispId(285)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(285)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001152 RID: 4434
		// (set) Token: 0x06001153 RID: 4435
		[DispId(286)]
		WdOpenFormat DefaultOpenFormat { [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06001154 RID: 4436
		// (set) Token: 0x06001155 RID: 4437
		[DispId(287)]
		bool PrintDraft { [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001156 RID: 4438
		// (set) Token: 0x06001157 RID: 4439
		[DispId(288)]
		bool PrintReverse { [DispId(288)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(288)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001158 RID: 4440
		// (set) Token: 0x06001159 RID: 4441
		[DispId(289)]
		bool MapPaperSize { [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x0600115A RID: 4442
		// (set) Token: 0x0600115B RID: 4443
		[DispId(290)]
		bool AutoFormatAsYouTypeApplyTables { [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x0600115C RID: 4444
		// (set) Token: 0x0600115D RID: 4445
		[DispId(291)]
		bool AutoFormatApplyFirstIndents { [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x0600115E RID: 4446
		// (set) Token: 0x0600115F RID: 4447
		[DispId(294)]
		bool AutoFormatMatchParentheses { [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06001160 RID: 4448
		// (set) Token: 0x06001161 RID: 4449
		[DispId(295)]
		bool AutoFormatReplaceFarEastDashes { [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06001162 RID: 4450
		// (set) Token: 0x06001163 RID: 4451
		[DispId(296)]
		bool AutoFormatDeleteAutoSpaces { [DispId(296)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(296)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06001164 RID: 4452
		// (set) Token: 0x06001165 RID: 4453
		[DispId(297)]
		bool AutoFormatAsYouTypeApplyFirstIndents { [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06001166 RID: 4454
		// (set) Token: 0x06001167 RID: 4455
		[DispId(298)]
		bool AutoFormatAsYouTypeApplyDates { [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06001168 RID: 4456
		// (set) Token: 0x06001169 RID: 4457
		[DispId(299)]
		bool AutoFormatAsYouTypeApplyClosings { [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x0600116A RID: 4458
		// (set) Token: 0x0600116B RID: 4459
		[DispId(300)]
		bool AutoFormatAsYouTypeMatchParentheses { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x0600116C RID: 4460
		// (set) Token: 0x0600116D RID: 4461
		[DispId(301)]
		bool AutoFormatAsYouTypeReplaceFarEastDashes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x0600116E RID: 4462
		// (set) Token: 0x0600116F RID: 4463
		[DispId(302)]
		bool AutoFormatAsYouTypeDeleteAutoSpaces { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06001170 RID: 4464
		// (set) Token: 0x06001171 RID: 4465
		[DispId(303)]
		bool AutoFormatAsYouTypeInsertClosings { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06001172 RID: 4466
		// (set) Token: 0x06001173 RID: 4467
		[DispId(304)]
		bool AutoFormatAsYouTypeAutoLetterWizard { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06001174 RID: 4468
		// (set) Token: 0x06001175 RID: 4469
		[DispId(305)]
		bool AutoFormatAsYouTypeInsertOvers { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06001176 RID: 4470
		// (set) Token: 0x06001177 RID: 4471
		[DispId(306)]
		bool DisplayGridLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06001178 RID: 4472
		// (set) Token: 0x06001179 RID: 4473
		[DispId(309)]
		bool MatchFuzzyCase { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x0600117A RID: 4474
		// (set) Token: 0x0600117B RID: 4475
		[DispId(310)]
		bool MatchFuzzyByte { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x0600117C RID: 4476
		// (set) Token: 0x0600117D RID: 4477
		[DispId(311)]
		bool MatchFuzzyHiragana { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x0600117E RID: 4478
		// (set) Token: 0x0600117F RID: 4479
		[DispId(312)]
		bool MatchFuzzySmallKana { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001180 RID: 4480
		// (set) Token: 0x06001181 RID: 4481
		[DispId(313)]
		bool MatchFuzzyDash { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001182 RID: 4482
		// (set) Token: 0x06001183 RID: 4483
		[DispId(314)]
		bool MatchFuzzyIterationMark { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001184 RID: 4484
		// (set) Token: 0x06001185 RID: 4485
		[DispId(315)]
		bool MatchFuzzyKanji { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001186 RID: 4486
		// (set) Token: 0x06001187 RID: 4487
		[DispId(316)]
		bool MatchFuzzyOldKana { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001188 RID: 4488
		// (set) Token: 0x06001189 RID: 4489
		[DispId(317)]
		bool MatchFuzzyProlongedSoundMark { [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600118A RID: 4490
		// (set) Token: 0x0600118B RID: 4491
		[DispId(318)]
		bool MatchFuzzyDZ { [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600118C RID: 4492
		// (set) Token: 0x0600118D RID: 4493
		[DispId(319)]
		bool MatchFuzzyBV { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600118E RID: 4494
		// (set) Token: 0x0600118F RID: 4495
		[DispId(320)]
		bool MatchFuzzyTC { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06001190 RID: 4496
		// (set) Token: 0x06001191 RID: 4497
		[DispId(321)]
		bool MatchFuzzyHF { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06001192 RID: 4498
		// (set) Token: 0x06001193 RID: 4499
		[DispId(322)]
		bool MatchFuzzyZJ { [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06001194 RID: 4500
		// (set) Token: 0x06001195 RID: 4501
		[DispId(323)]
		bool MatchFuzzyAY { [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06001196 RID: 4502
		// (set) Token: 0x06001197 RID: 4503
		[DispId(324)]
		bool MatchFuzzyKiKu { [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06001198 RID: 4504
		// (set) Token: 0x06001199 RID: 4505
		[DispId(325)]
		bool MatchFuzzyPunctuation { [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x0600119A RID: 4506
		// (set) Token: 0x0600119B RID: 4507
		[DispId(326)]
		bool MatchFuzzySpace { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x0600119C RID: 4508
		// (set) Token: 0x0600119D RID: 4509
		[DispId(327)]
		bool ApplyFarEastFontsToAscii { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x0600119E RID: 4510
		// (set) Token: 0x0600119F RID: 4511
		[DispId(328)]
		bool ConvertHighAnsiToFarEast { [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060011A0 RID: 4512
		// (set) Token: 0x060011A1 RID: 4513
		[DispId(330)]
		bool PrintOddPagesInAscendingOrder { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060011A2 RID: 4514
		// (set) Token: 0x060011A3 RID: 4515
		[DispId(331)]
		bool PrintEvenPagesInAscendingOrder { [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060011A4 RID: 4516
		// (set) Token: 0x060011A5 RID: 4517
		[DispId(337)]
		WdColorIndex DefaultBorderColorIndex { [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060011A6 RID: 4518
		// (set) Token: 0x060011A7 RID: 4519
		[DispId(338)]
		bool EnableMisusedWordsDictionary { [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060011A8 RID: 4520
		// (set) Token: 0x060011A9 RID: 4521
		[DispId(339)]
		bool AllowCombinedAuxiliaryForms { [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060011AA RID: 4522
		// (set) Token: 0x060011AB RID: 4523
		[DispId(340)]
		bool HangulHanjaFastConversion { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060011AC RID: 4524
		// (set) Token: 0x060011AD RID: 4525
		[DispId(341)]
		bool CheckHangulEndings { [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060011AE RID: 4526
		// (set) Token: 0x060011AF RID: 4527
		[DispId(342)]
		bool EnableHangulHanjaRecentOrdering { [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060011B0 RID: 4528
		// (set) Token: 0x060011B1 RID: 4529
		[DispId(343)]
		WdMultipleWordConversionsMode MultipleWordConversionsMode { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060011B2 RID: 4530
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWPHelpOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandKeyHelp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocNavigationKeys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MouseSimulation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DemoGuidance, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DemoSpeed, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HelpType);

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060011B3 RID: 4531
		// (set) Token: 0x060011B4 RID: 4532
		[DispId(344)]
		WdColor DefaultBorderColor { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060011B5 RID: 4533
		// (set) Token: 0x060011B6 RID: 4534
		[DispId(345)]
		bool AllowPixelUnits { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060011B7 RID: 4535
		// (set) Token: 0x060011B8 RID: 4536
		[DispId(346)]
		bool UseCharacterUnit { [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060011B9 RID: 4537
		// (set) Token: 0x060011BA RID: 4538
		[DispId(347)]
		bool AllowCompoundNounProcessing { [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060011BB RID: 4539
		// (set) Token: 0x060011BC RID: 4540
		[DispId(399)]
		bool AutoKeyboardSwitching { [DispId(399)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(399)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060011BD RID: 4541
		// (set) Token: 0x060011BE RID: 4542
		[DispId(400)]
		WdDocumentViewDirection DocumentViewDirection { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x060011BF RID: 4543
		// (set) Token: 0x060011C0 RID: 4544
		[DispId(401)]
		WdArabicNumeral ArabicNumeral { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060011C1 RID: 4545
		// (set) Token: 0x060011C2 RID: 4546
		[DispId(402)]
		WdMonthNames MonthNames { [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x060011C3 RID: 4547
		// (set) Token: 0x060011C4 RID: 4548
		[DispId(403)]
		WdCursorMovement CursorMovement { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060011C5 RID: 4549
		// (set) Token: 0x060011C6 RID: 4550
		[DispId(404)]
		WdVisualSelection VisualSelection { [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060011C7 RID: 4551
		// (set) Token: 0x060011C8 RID: 4552
		[DispId(405)]
		bool ShowDiacritics { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060011C9 RID: 4553
		// (set) Token: 0x060011CA RID: 4554
		[DispId(406)]
		bool ShowControlCharacters { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060011CB RID: 4555
		// (set) Token: 0x060011CC RID: 4556
		[DispId(407)]
		bool AddControlCharacters { [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060011CD RID: 4557
		// (set) Token: 0x060011CE RID: 4558
		[DispId(408)]
		bool AddBiDirectionalMarksWhenSavingTextFile { [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060011CF RID: 4559
		// (set) Token: 0x060011D0 RID: 4560
		[DispId(409)]
		bool StrictInitialAlefHamza { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060011D1 RID: 4561
		// (set) Token: 0x060011D2 RID: 4562
		[DispId(410)]
		bool StrictFinalYaa { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060011D3 RID: 4563
		// (set) Token: 0x060011D4 RID: 4564
		[DispId(411)]
		WdHebSpellStart HebrewMode { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060011D5 RID: 4565
		// (set) Token: 0x060011D6 RID: 4566
		[DispId(412)]
		WdAraSpeller ArabicMode { [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060011D7 RID: 4567
		// (set) Token: 0x060011D8 RID: 4568
		[DispId(413)]
		bool AllowClickAndTypeMouse { [DispId(413)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(413)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060011D9 RID: 4569
		// (set) Token: 0x060011DA RID: 4570
		[DispId(415)]
		bool UseGermanSpellingReform { [DispId(415)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(415)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060011DB RID: 4571
		// (set) Token: 0x060011DC RID: 4572
		[DispId(418)]
		WdHighAnsiText InterpretHighAnsi { [DispId(418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060011DD RID: 4573
		// (set) Token: 0x060011DE RID: 4574
		[DispId(419)]
		bool AddHebDoubleQuote { [DispId(419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060011DF RID: 4575
		// (set) Token: 0x060011E0 RID: 4576
		[DispId(420)]
		bool UseDiffDiacColor { [DispId(420)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(420)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060011E1 RID: 4577
		// (set) Token: 0x060011E2 RID: 4578
		[DispId(421)]
		WdColor DiacriticColorVal { [DispId(421)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(421)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060011E3 RID: 4579
		// (set) Token: 0x060011E4 RID: 4580
		[DispId(423)]
		bool OptimizeForWord97byDefault { [DispId(423)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(423)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060011E5 RID: 4581
		// (set) Token: 0x060011E6 RID: 4582
		[DispId(424)]
		bool LocalNetworkFile { [DispId(424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060011E7 RID: 4583
		// (set) Token: 0x060011E8 RID: 4584
		[DispId(425)]
		bool TypeNReplace { [DispId(425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060011E9 RID: 4585
		// (set) Token: 0x060011EA RID: 4586
		[DispId(426)]
		bool SequenceCheck { [DispId(426)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(426)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060011EB RID: 4587
		// (set) Token: 0x060011EC RID: 4588
		[DispId(427)]
		bool BackgroundOpen { [DispId(427)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(427)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060011ED RID: 4589
		// (set) Token: 0x060011EE RID: 4590
		[DispId(428)]
		bool DisableFeaturesbyDefault { [DispId(428)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(428)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060011EF RID: 4591
		// (set) Token: 0x060011F0 RID: 4592
		[DispId(429)]
		bool PasteAdjustWordSpacing { [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060011F1 RID: 4593
		// (set) Token: 0x060011F2 RID: 4594
		[DispId(430)]
		bool PasteAdjustParagraphSpacing { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060011F3 RID: 4595
		// (set) Token: 0x060011F4 RID: 4596
		[DispId(431)]
		bool PasteAdjustTableFormatting { [DispId(431)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(431)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060011F5 RID: 4597
		// (set) Token: 0x060011F6 RID: 4598
		[DispId(432)]
		bool PasteSmartStyleBehavior { [DispId(432)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(432)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060011F7 RID: 4599
		// (set) Token: 0x060011F8 RID: 4600
		[DispId(433)]
		bool PasteMergeFromPPT { [DispId(433)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(433)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x060011F9 RID: 4601
		// (set) Token: 0x060011FA RID: 4602
		[DispId(434)]
		bool PasteMergeFromXL { [DispId(434)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(434)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x060011FB RID: 4603
		// (set) Token: 0x060011FC RID: 4604
		[DispId(435)]
		bool CtrlClickHyperlinkToOpen { [DispId(435)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(435)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060011FD RID: 4605
		// (set) Token: 0x060011FE RID: 4606
		[DispId(436)]
		WdWrapTypeMerged PictureWrapType { [DispId(436)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(436)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060011FF RID: 4607
		// (set) Token: 0x06001200 RID: 4608
		[DispId(437)]
		WdDisableFeaturesIntroducedAfter DisableFeaturesIntroducedAfterbyDefault { [DispId(437)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(437)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06001201 RID: 4609
		// (set) Token: 0x06001202 RID: 4610
		[DispId(438)]
		bool PasteSmartCutPaste { [DispId(438)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(438)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06001203 RID: 4611
		// (set) Token: 0x06001204 RID: 4612
		[DispId(439)]
		bool DisplayPasteOptions { [DispId(439)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(439)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06001205 RID: 4613
		// (set) Token: 0x06001206 RID: 4614
		[DispId(441)]
		bool PromptUpdateStyle { [DispId(441)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(441)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06001207 RID: 4615
		// (set) Token: 0x06001208 RID: 4616
		[DispId(442)]
		string DefaultEPostageApp { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001209 RID: 4617
		// (set) Token: 0x0600120A RID: 4618
		[DispId(443)]
		MsoEncoding DefaultTextEncoding { [DispId(443)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(443)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x0600120B RID: 4619
		// (set) Token: 0x0600120C RID: 4620
		[DispId(444)]
		bool LabelSmartTags { [DispId(444)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(444)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x0600120D RID: 4621
		// (set) Token: 0x0600120E RID: 4622
		[DispId(445)]
		bool DisplaySmartTagButtons { [DispId(445)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(445)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x0600120F RID: 4623
		// (set) Token: 0x06001210 RID: 4624
		[DispId(446)]
		bool WarnBeforeSavingPrintingSendingMarkup { [DispId(446)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(446)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001211 RID: 4625
		// (set) Token: 0x06001212 RID: 4626
		[DispId(447)]
		bool StoreRSIDOnSave { [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001213 RID: 4627
		// (set) Token: 0x06001214 RID: 4628
		[DispId(448)]
		bool ShowFormatError { [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001215 RID: 4629
		// (set) Token: 0x06001216 RID: 4630
		[DispId(449)]
		bool FormatScanning { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06001217 RID: 4631
		// (set) Token: 0x06001218 RID: 4632
		[DispId(450)]
		bool PasteMergeLists { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001219 RID: 4633
		// (set) Token: 0x0600121A RID: 4634
		[DispId(451)]
		bool AutoCreateNewDrawings { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600121B RID: 4635
		// (set) Token: 0x0600121C RID: 4636
		[DispId(452)]
		bool SmartParaSelection { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600121D RID: 4637
		// (set) Token: 0x0600121E RID: 4638
		[DispId(453)]
		WdRevisionsBalloonPrintOrientation RevisionsBalloonPrintOrientation { [DispId(453)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(453)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600121F RID: 4639
		// (set) Token: 0x06001220 RID: 4640
		[DispId(454)]
		WdColorIndex CommentsColor { [DispId(454)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(454)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06001221 RID: 4641
		// (set) Token: 0x06001222 RID: 4642
		[DispId(455)]
		bool PrintXMLTag { [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06001223 RID: 4643
		// (set) Token: 0x06001224 RID: 4644
		[DispId(456)]
		bool PrintBackgrounds { [DispId(456)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(456)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001225 RID: 4645
		// (set) Token: 0x06001226 RID: 4646
		[DispId(457)]
		bool AllowReadingMode { [DispId(457)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(457)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001227 RID: 4647
		// (set) Token: 0x06001228 RID: 4648
		[DispId(458)]
		bool ShowMarkupOpenSave { [DispId(458)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(458)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001229 RID: 4649
		// (set) Token: 0x0600122A RID: 4650
		[DispId(459)]
		bool SmartCursoring { [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
