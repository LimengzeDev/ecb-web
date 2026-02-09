using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200013D RID: 317
	[Guid("000208AF-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDialogSheet
	{
		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060014BF RID: 5311
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060014C0 RID: 5312
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060014C1 RID: 5313
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060014C2 RID: 5314
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060014C3 RID: 5315
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x060014C4 RID: 5316
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060014C5 RID: 5317
		[DispId(1373)]
		string CodeName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060014C6 RID: 5318
		// (set) Token: 0x060014C7 RID: 5319
		[DispId(-2147418112)]
		string _CodeName { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060014C8 RID: 5320
		[DispId(486)]
		int Index { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060014C9 RID: 5321
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060014CA RID: 5322
		// (set) Token: 0x060014CB RID: 5323
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060014CC RID: 5324
		[DispId(502)]
		object Next { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060014CD RID: 5325
		// (set) Token: 0x060014CE RID: 5326
		[DispId(628)]
		string OnDoubleClick { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060014CF RID: 5327
		// (set) Token: 0x060014D0 RID: 5328
		[DispId(1031)]
		string OnSheetActivate { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060014D1 RID: 5329
		// (set) Token: 0x060014D2 RID: 5330
		[DispId(1081)]
		string OnSheetDeactivate { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060014D3 RID: 5331
		[DispId(998)]
		PageSetup PageSetup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060014D4 RID: 5332
		[DispId(503)]
		object Previous { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060014D5 RID: 5333
		[LCIDConversion(7)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x060014D6 RID: 5334
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x060014D7 RID: 5335
		[LCIDConversion(5)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060014D8 RID: 5336
		[DispId(292)]
		bool ProtectContents { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060014D9 RID: 5337
		[DispId(293)]
		bool ProtectDrawingObjects { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x060014DA RID: 5338
		[DispId(1159)]
		bool ProtectionMode { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060014DB RID: 5339
		[DispId(294)]
		bool ProtectScenarios { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060014DC RID: 5340
		[TypeLibFunc(1088)]
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x060014DD RID: 5341
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060014DE RID: 5342
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x060014DF RID: 5343
		// (set) Token: 0x060014E0 RID: 5344
		[DispId(558)]
		XlSheetVisibility Visible { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060014E1 RID: 5345
		[DispId(1377)]
		Shapes Shapes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060014E2 RID: 5346
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy29();

		// Token: 0x060014E3 RID: 5347
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060014E4 RID: 5348
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy31();

		// Token: 0x060014E5 RID: 5349
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy32();

		// Token: 0x060014E6 RID: 5350
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060014E7 RID: 5351
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy34();

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060014E8 RID: 5352
		// (set) Token: 0x060014E9 RID: 5353
		[DispId(1424)]
		bool EnableCalculation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060014EA RID: 5354
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy36();

		// Token: 0x060014EB RID: 5355
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060014EC RID: 5356
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060014ED RID: 5357
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x060014EE RID: 5358
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy40();

		// Token: 0x060014EF RID: 5359
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy41();

		// Token: 0x060014F0 RID: 5360
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy42();

		// Token: 0x060014F1 RID: 5361
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy43();

		// Token: 0x060014F2 RID: 5362
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy44();

		// Token: 0x060014F3 RID: 5363
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy45();

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060014F4 RID: 5364
		// (set) Token: 0x060014F5 RID: 5365
		[DispId(643)]
		bool DisplayAutomaticPageBreaks { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060014F6 RID: 5366
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060014F7 RID: 5367
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060014F8 RID: 5368
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060014F9 RID: 5369
		// (set) Token: 0x060014FA RID: 5370
		[DispId(1156)]
		bool EnableAutoFilter { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060014FB RID: 5371
		// (set) Token: 0x060014FC RID: 5372
		[DispId(1425)]
		XlEnableSelection EnableSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060014FD RID: 5373
		// (set) Token: 0x060014FE RID: 5374
		[DispId(1157)]
		bool EnableOutlining { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060014FF RID: 5375
		// (set) Token: 0x06001500 RID: 5376
		[DispId(1158)]
		bool EnablePivotTable { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001501 RID: 5377
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06001502 RID: 5378
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06001503 RID: 5379
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy56();

		// Token: 0x06001504 RID: 5380
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetAllPageBreaks();

		// Token: 0x06001505 RID: 5381
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001506 RID: 5382
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001507 RID: 5383
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001508 RID: 5384
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001509 RID: 5385
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x0600150A RID: 5386
		[DispId(442)]
		Names Names { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600150B RID: 5387
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600150C RID: 5388
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy65();

		// Token: 0x0600150D RID: 5389
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy66();

		// Token: 0x0600150E RID: 5390
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy67();

		// Token: 0x0600150F RID: 5391
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001510 RID: 5392
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy69();

		// Token: 0x06001511 RID: 5393
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001512 RID: 5394
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x06001513 RID: 5395
		[TypeLibFunc(1088)]
		[LCIDConversion(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel);

		// Token: 0x06001514 RID: 5396
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001515 RID: 5397
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy74();

		// Token: 0x06001516 RID: 5398
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy75();

		// Token: 0x06001517 RID: 5399
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy76();

		// Token: 0x06001518 RID: 5400
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001519 RID: 5401
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy78();

		// Token: 0x0600151A RID: 5402
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy79();

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600151B RID: 5403
		// (set) Token: 0x0600151C RID: 5404
		[DispId(1433)]
		string ScrollArea { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600151D RID: 5405
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600151E RID: 5406
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy82();

		// Token: 0x0600151F RID: 5407
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy83();

		// Token: 0x06001520 RID: 5408
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001521 RID: 5409
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy85();

		// Token: 0x06001522 RID: 5410
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy86();

		// Token: 0x06001523 RID: 5411
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001524 RID: 5412
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy88();

		// Token: 0x06001525 RID: 5413
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy89();

		// Token: 0x06001526 RID: 5414
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy90();

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06001527 RID: 5415
		[DispId(1418)]
		HPageBreaks HPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06001528 RID: 5416
		[DispId(1419)]
		VPageBreaks VPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06001529 RID: 5417
		[DispId(1434)]
		QueryTables QueryTables { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x0600152A RID: 5418
		// (set) Token: 0x0600152B RID: 5419
		[DispId(1435)]
		bool DisplayPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x0600152C RID: 5420
		[DispId(575)]
		Comments Comments { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x0600152D RID: 5421
		[DispId(1393)]
		Hyperlinks Hyperlinks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600152E RID: 5422
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearCircles();

		// Token: 0x0600152F RID: 5423
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CircleInvalid();

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06001530 RID: 5424
		// (set) Token: 0x06001531 RID: 5425
		[DispId(648)]
		int _DisplayRightToLeft { [LCIDConversion(0)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1088)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06001532 RID: 5426
		[DispId(793)]
		AutoFilter AutoFilter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06001533 RID: 5427
		// (set) Token: 0x06001534 RID: 5428
		[DispId(1774)]
		bool DisplayRightToLeft { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06001535 RID: 5429
		[DispId(1816)]
		Scripts Scripts { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001536 RID: 5430
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06001537 RID: 5431
		[LCIDConversion(6)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreFinalYaa, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellScript);

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001538 RID: 5432
		[DispId(1041)]
		Tab Tab { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06001539 RID: 5433
		[DispId(2021)]
		MsoEnvelope MailEnvelope { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600153A RID: 5434
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x0600153B RID: 5435
		[DispId(2030)]
		CustomProperties CustomProperties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600153C RID: 5436
		[DispId(2016)]
		SmartTags SmartTags { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x0600153D RID: 5437
		[DispId(176)]
		Protection Protection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600153E RID: 5438
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NoHTMLFormatting);

		// Token: 0x0600153F RID: 5439
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowSorting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFiltering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowUsingPivotTables);

		// Token: 0x06001540 RID: 5440
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy113();

		// Token: 0x06001541 RID: 5441
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy114();

		// Token: 0x06001542 RID: 5442
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy115();

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001543 RID: 5443
		// (set) Token: 0x06001544 RID: 5444
		[DispId(857)]
		object DefaultButton { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06001545 RID: 5445
		[DispId(839)]
		DialogFrame DialogFrame { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001546 RID: 5446
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object EditBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001547 RID: 5447
		// (set) Token: 0x06001548 RID: 5448
		[DispId(814)]
		object Focus { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001549 RID: 5449
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Hide([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Cancel);

		// Token: 0x0600154A RID: 5450
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Show();
	}
}
