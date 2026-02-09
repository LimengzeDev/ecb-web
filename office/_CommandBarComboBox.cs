using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000054 RID: 84
	[Guid("000C030C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _CommandBarComboBox : CommandBarControl
	{
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000197 RID: 407
		[DispId(-5000)]
		object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000198 RID: 408
		[DispId(-5001)]
		int accChildCount { [DispId(-5001)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000199 RID: 409
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600019A RID: 410
		// (set) Token: 0x060001AA RID: 426
		[DispId(-5003)]
		string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600019B RID: 411
		// (set) Token: 0x060001AB RID: 427
		[DispId(-5004)]
		string accValue { [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600019C RID: 412
		[DispId(-5005)]
		string accDescription { [TypeLibFunc(1088)] [DispId(-5005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600019D RID: 413
		[DispId(-5006)]
		object accRole { [DispId(-5006)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600019E RID: 414
		[DispId(-5007)]
		object accState { [DispId(-5007)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600019F RID: 415
		[DispId(-5008)]
		string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001A0 RID: 416
		[DispId(-5009)]
		int accHelpTopic { [TypeLibFunc(1088)] [DispId(-5009)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001A1 RID: 417
		[DispId(-5010)]
		string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001A2 RID: 418
		[DispId(-5011)]
		object accFocus { [DispId(-5011)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001A3 RID: 419
		[DispId(-5012)]
		object accSelection { [TypeLibFunc(1088)] [DispId(-5012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001A4 RID: 420
		[DispId(-5013)]
		string accDefaultAction { [DispId(-5013)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060001A5 RID: 421
		[DispId(-5014)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060001A6 RID: 422
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060001A7 RID: 423
		[TypeLibFunc(1088)]
		[DispId(-5016)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x060001A8 RID: 424
		[TypeLibFunc(1088)]
		[DispId(-5017)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x060001A9 RID: 425
		[TypeLibFunc(1088)]
		[DispId(-5018)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001AC RID: 428
		[DispId(1610809344)]
		object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001AD RID: 429
		[DispId(1610809345)]
		int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001AE RID: 430
		// (set) Token: 0x060001AF RID: 431
		[DispId(1610874880)]
		bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001B0 RID: 432
		[DispId(1610874882)]
		bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001B1 RID: 433
		// (set) Token: 0x060001B2 RID: 434
		[DispId(1610874883)]
		string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001B3 RID: 435
		[DispId(1610874885)]
		object Control { [TypeLibFunc(64)] [DispId(1610874885)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001B4 RID: 436
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x060001B5 RID: 437
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001B6 RID: 438
		// (set) Token: 0x060001B7 RID: 439
		[DispId(1610874888)]
		string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060001B8 RID: 440
		// (set) Token: 0x060001B9 RID: 441
		[DispId(1610874890)]
		bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001BA RID: 442
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060001BB RID: 443
		// (set) Token: 0x060001BC RID: 444
		[DispId(1610874893)]
		int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001BD RID: 445
		// (set) Token: 0x060001BE RID: 446
		[DispId(1610874895)]
		int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060001BF RID: 447
		// (set) Token: 0x060001C0 RID: 448
		[DispId(1610874897)]
		string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001C1 RID: 449
		[DispId(1610874899)]
		int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060001C2 RID: 450
		[DispId(1610874900)]
		int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060001C3 RID: 451
		[DispId(1610874901)]
		int InstanceId { [DispId(1610874901)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060001C4 RID: 452
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060001C5 RID: 453
		[DispId(1610874903)]
		int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060001C6 RID: 454
		// (set) Token: 0x060001C7 RID: 455
		[DispId(1610874904)]
		MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060001C8 RID: 456
		// (set) Token: 0x060001C9 RID: 457
		[DispId(1610874906)]
		string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060001CA RID: 458
		[DispId(1610874908)]
		CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060001CB RID: 459
		// (set) Token: 0x060001CC RID: 460
		[DispId(1610874909)]
		string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060001CD RID: 461
		// (set) Token: 0x060001CE RID: 462
		[DispId(1610874911)]
		int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001CF RID: 463
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x060001D0 RID: 464
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060001D1 RID: 465
		// (set) Token: 0x060001D2 RID: 466
		[DispId(1610874915)]
		string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060001D3 RID: 467
		// (set) Token: 0x060001D4 RID: 468
		[DispId(1610874917)]
		string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060001D5 RID: 469
		[DispId(1610874919)]
		int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060001D6 RID: 470
		[DispId(1610874920)]
		MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060001D7 RID: 471
		// (set) Token: 0x060001D8 RID: 472
		[DispId(1610874921)]
		bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060001D9 RID: 473
		// (set) Token: 0x060001DA RID: 474
		[DispId(1610874923)]
		int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060001DB RID: 475
		[DispId(1610874925)]
		bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060001DC RID: 476
		[TypeLibFunc(64)]
		[DispId(1610874926)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved1();

		// Token: 0x060001DD RID: 477
		[TypeLibFunc(64)]
		[DispId(1610874927)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved2();

		// Token: 0x060001DE RID: 478
		[DispId(1610874928)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved3();

		// Token: 0x060001DF RID: 479
		[DispId(1610874929)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved4();

		// Token: 0x060001E0 RID: 480
		[DispId(1610874930)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved5();

		// Token: 0x060001E1 RID: 481
		[TypeLibFunc(64)]
		[DispId(1610874931)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved6();

		// Token: 0x060001E2 RID: 482
		[DispId(1610874932)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved7();

		// Token: 0x060001E3 RID: 483
		[DispId(1610940416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddItem([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060001E4 RID: 484
		[DispId(1610940417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060001E5 RID: 485
		// (set) Token: 0x060001E6 RID: 486
		[DispId(1610940418)]
		int DropDownLines { [DispId(1610940418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060001E7 RID: 487
		// (set) Token: 0x060001E8 RID: 488
		[DispId(1610940420)]
		int DropDownWidth { [DispId(1610940420)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940420)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060001E9 RID: 489
		// (set) Token: 0x060001EA RID: 490
		[DispId(1610940422)]
		string List { [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060001EB RID: 491
		[DispId(1610940424)]
		int ListCount { [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060001EC RID: 492
		// (set) Token: 0x060001ED RID: 493
		[DispId(1610940425)]
		int ListHeaderCount { [DispId(1610940425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060001EE RID: 494
		// (set) Token: 0x060001EF RID: 495
		[DispId(1610940427)]
		int ListIndex { [DispId(1610940427)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940427)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001F0 RID: 496
		[DispId(1610940429)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveItem([In] int Index);

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060001F1 RID: 497
		// (set) Token: 0x060001F2 RID: 498
		[DispId(1610940430)]
		MsoComboStyle Style { [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060001F3 RID: 499
		// (set) Token: 0x060001F4 RID: 500
		[DispId(1610940432)]
		string Text { [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060001F5 RID: 501
		[DispId(1610940434)]
		object InstanceIdPtr { [DispId(1610940434)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
