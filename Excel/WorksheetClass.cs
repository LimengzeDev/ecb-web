using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020002DF RID: 735
	[TypeLibType(2)]
	[Guid("00020820-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Excel.DocEvents\0\0")]
	[ComImport]
	public class WorksheetClass : _Worksheet, Worksheet, DocEvents_Event
	{
		// Token: 0x06003C0B RID: 15371
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern WorksheetClass();

		// Token: 0x17001DCA RID: 7626
		// (get) Token: 0x06003C0C RID: 15372
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DCB RID: 7627
		// (get) Token: 0x06003C0D RID: 15373
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DCC RID: 7628
		// (get) Token: 0x06003C0E RID: 15374
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003C0F RID: 15375
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x06003C10 RID: 15376
		[DispId(551)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06003C11 RID: 15377
		[LCIDConversion(0)]
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x17001DCD RID: 7629
		// (get) Token: 0x06003C12 RID: 15378
		[DispId(1373)]
		public virtual extern string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001DCE RID: 7630
		// (get) Token: 0x06003C13 RID: 15379
		// (set) Token: 0x06003C14 RID: 15380
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DCF RID: 7631
		// (get) Token: 0x06003C15 RID: 15381
		[DispId(486)]
		public virtual extern int Index { [LCIDConversion(0)] [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003C16 RID: 15382
		[DispId(637)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17001DD0 RID: 7632
		// (get) Token: 0x06003C17 RID: 15383
		// (set) Token: 0x06003C18 RID: 15384
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DD1 RID: 7633
		// (get) Token: 0x06003C19 RID: 15385
		[DispId(502)]
		public virtual extern object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001DD2 RID: 7634
		// (get) Token: 0x06003C1A RID: 15386
		// (set) Token: 0x06003C1B RID: 15387
		[DispId(628)]
		public virtual extern string OnDoubleClick { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(628)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(628)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DD3 RID: 7635
		// (get) Token: 0x06003C1C RID: 15388
		// (set) Token: 0x06003C1D RID: 15389
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DD4 RID: 7636
		// (get) Token: 0x06003C1E RID: 15390
		// (set) Token: 0x06003C1F RID: 15391
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [DispId(1081)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DD5 RID: 7637
		// (get) Token: 0x06003C20 RID: 15392
		[DispId(998)]
		public virtual extern PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DD6 RID: 7638
		// (get) Token: 0x06003C21 RID: 15393
		[DispId(503)]
		public virtual extern object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003C22 RID: 15394
		[TypeLibFunc(1088)]
		[LCIDConversion(7)]
		[DispId(905)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06003C23 RID: 15395
		[LCIDConversion(1)]
		[DispId(281)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06003C24 RID: 15396
		[LCIDConversion(5)]
		[DispId(282)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x17001DD7 RID: 7639
		// (get) Token: 0x06003C25 RID: 15397
		[DispId(292)]
		public virtual extern bool ProtectContents { [DispId(292)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DD8 RID: 7640
		// (get) Token: 0x06003C26 RID: 15398
		[DispId(293)]
		public virtual extern bool ProtectDrawingObjects { [DispId(293)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DD9 RID: 7641
		// (get) Token: 0x06003C27 RID: 15399
		[DispId(1159)]
		public virtual extern bool ProtectionMode { [LCIDConversion(0)] [DispId(1159)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DDA RID: 7642
		// (get) Token: 0x06003C28 RID: 15400
		[DispId(294)]
		public virtual extern bool ProtectScenarios { [DispId(294)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003C29 RID: 15401
		[DispId(284)]
		[LCIDConversion(9)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06003C2A RID: 15402
		[LCIDConversion(1)]
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003C2B RID: 15403
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17001DDB RID: 7643
		// (get) Token: 0x06003C2C RID: 15404
		// (set) Token: 0x06003C2D RID: 15405
		[DispId(558)]
		public virtual extern XlSheetVisibility Visible { [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DDC RID: 7644
		// (get) Token: 0x06003C2E RID: 15406
		[DispId(1377)]
		public virtual extern Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DDD RID: 7645
		// (get) Token: 0x06003C2F RID: 15407
		// (set) Token: 0x06003C30 RID: 15408
		[DispId(401)]
		public virtual extern bool TransitionExpEval { [TypeLibFunc(1024)] [DispId(401)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [TypeLibFunc(1024)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003C31 RID: 15409
		[TypeLibFunc(64)]
		[DispId(760)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DDE RID: 7646
		// (get) Token: 0x06003C32 RID: 15410
		// (set) Token: 0x06003C33 RID: 15411
		[DispId(792)]
		public virtual extern bool AutoFilterMode { [LCIDConversion(0)] [DispId(792)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(792)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003C34 RID: 15412
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06003C35 RID: 15413
		[TypeLibFunc(64)]
		[DispId(557)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C36 RID: 15414
		[DispId(279)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Calculate();

		// Token: 0x17001DDF RID: 7647
		// (get) Token: 0x06003C37 RID: 15415
		// (set) Token: 0x06003C38 RID: 15416
		[DispId(1424)]
		public virtual extern bool EnableCalculation { [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DE0 RID: 7648
		// (get) Token: 0x06003C39 RID: 15417
		[DispId(238)]
		public virtual extern Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C3A RID: 15418
		[LCIDConversion(1)]
		[DispId(1060)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C3B RID: 15419
		[LCIDConversion(1)]
		[DispId(824)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C3C RID: 15420
		[LCIDConversion(4)]
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x17001DE1 RID: 7649
		// (get) Token: 0x06003C3D RID: 15421
		[DispId(1069)]
		public virtual extern Range CircularReference { [LCIDConversion(0)] [DispId(1069)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C3E RID: 15422
		[DispId(970)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClearArrows();

		// Token: 0x17001DE2 RID: 7650
		// (get) Token: 0x06003C3F RID: 15423
		[DispId(241)]
		public virtual extern Range Columns { [TypeLibFunc(1024)] [DispId(241)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DE3 RID: 7651
		// (get) Token: 0x06003C40 RID: 15424
		[DispId(789)]
		public virtual extern XlConsolidationFunction ConsolidationFunction { [DispId(789)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DE4 RID: 7652
		// (get) Token: 0x06003C41 RID: 15425
		[DispId(790)]
		public virtual extern object ConsolidationOptions { [DispId(790)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001DE5 RID: 7653
		// (get) Token: 0x06003C42 RID: 15426
		[DispId(791)]
		public virtual extern object ConsolidationSources { [LCIDConversion(0)] [DispId(791)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001DE6 RID: 7654
		// (get) Token: 0x06003C43 RID: 15427
		// (set) Token: 0x06003C44 RID: 15428
		[DispId(643)]
		public virtual extern bool DisplayAutomaticPageBreaks { [DispId(643)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(643)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003C45 RID: 15429
		[TypeLibFunc(64)]
		[DispId(772)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C46 RID: 15430
		[DispId(88)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C47 RID: 15431
		[DispId(836)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DE7 RID: 7655
		// (get) Token: 0x06003C48 RID: 15432
		// (set) Token: 0x06003C49 RID: 15433
		[DispId(1156)]
		public virtual extern bool EnableAutoFilter { [LCIDConversion(0)] [DispId(1156)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1156)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DE8 RID: 7656
		// (get) Token: 0x06003C4A RID: 15434
		// (set) Token: 0x06003C4B RID: 15435
		[DispId(1425)]
		public virtual extern XlEnableSelection EnableSelection { [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DE9 RID: 7657
		// (get) Token: 0x06003C4C RID: 15436
		// (set) Token: 0x06003C4D RID: 15437
		[DispId(1157)]
		public virtual extern bool EnableOutlining { [DispId(1157)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1157)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DEA RID: 7658
		// (get) Token: 0x06003C4E RID: 15438
		// (set) Token: 0x06003C4F RID: 15439
		[DispId(1158)]
		public virtual extern bool EnablePivotTable { [LCIDConversion(0)] [DispId(1158)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003C50 RID: 15440
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06003C51 RID: 15441
		[DispId(-5)]
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x17001DEB RID: 7659
		// (get) Token: 0x06003C52 RID: 15442
		[DispId(800)]
		public virtual extern bool FilterMode { [LCIDConversion(0)] [DispId(800)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003C53 RID: 15443
		[DispId(1426)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetAllPageBreaks();

		// Token: 0x06003C54 RID: 15444
		[LCIDConversion(1)]
		[DispId(834)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C55 RID: 15445
		[DispId(1113)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C56 RID: 15446
		[LCIDConversion(1)]
		[DispId(841)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C57 RID: 15447
		[LCIDConversion(1)]
		[DispId(767)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C58 RID: 15448
		[DispId(832)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DEC RID: 7660
		// (get) Token: 0x06003C59 RID: 15449
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C5A RID: 15450
		[LCIDConversion(1)]
		[DispId(799)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DED RID: 7661
		// (get) Token: 0x06003C5B RID: 15451
		// (set) Token: 0x06003C5C RID: 15452
		[DispId(625)]
		public virtual extern string OnCalculate { [TypeLibFunc(64)] [DispId(625)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(625)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DEE RID: 7662
		// (get) Token: 0x06003C5D RID: 15453
		// (set) Token: 0x06003C5E RID: 15454
		[DispId(629)]
		public virtual extern string OnData { [TypeLibFunc(64)] [DispId(629)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(629)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DEF RID: 7663
		// (get) Token: 0x06003C5F RID: 15455
		// (set) Token: 0x06003C60 RID: 15456
		[DispId(627)]
		public virtual extern string OnEntry { [DispId(627)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(627)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003C61 RID: 15457
		[DispId(826)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DF0 RID: 7664
		// (get) Token: 0x06003C62 RID: 15458
		[DispId(102)]
		public virtual extern Outline Outline { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C63 RID: 15459
		[LCIDConversion(1)]
		[DispId(801)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C64 RID: 15460
		[LCIDConversion(2)]
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x06003C65 RID: 15461
		[DispId(1027)]
		[TypeLibFunc(1088)]
		[LCIDConversion(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel);

		// Token: 0x06003C66 RID: 15462
		[DispId(771)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C67 RID: 15463
		[LCIDConversion(1)]
		[DispId(690)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object PivotTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C68 RID: 15464
		[DispId(684)]
		[LCIDConversion(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern PivotTable PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x17001DF1 RID: 7665
		// (get) Token: 0x06003C69 RID: 15465
		[DispId(197)]
		public virtual extern Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C6A RID: 15466
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(774)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DF2 RID: 7666
		// (get) Token: 0x06003C6B RID: 15467
		[DispId(258)]
		public virtual extern Range Rows { [TypeLibFunc(1024)] [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C6C RID: 15468
		[LCIDConversion(1)]
		[DispId(908)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Scenarios([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DF3 RID: 7667
		// (get) Token: 0x06003C6D RID: 15469
		// (set) Token: 0x06003C6E RID: 15470
		[DispId(1433)]
		public virtual extern string ScrollArea { [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003C6F RID: 15471
		[DispId(830)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C70 RID: 15472
		[LCIDConversion(0)]
		[DispId(794)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowAllData();

		// Token: 0x06003C71 RID: 15473
		[DispId(409)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowDataForm();

		// Token: 0x06003C72 RID: 15474
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(838)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DF4 RID: 7668
		// (get) Token: 0x06003C73 RID: 15475
		[DispId(407)]
		public virtual extern double StandardHeight { [DispId(407)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DF5 RID: 7669
		// (get) Token: 0x06003C74 RID: 15476
		// (set) Token: 0x06003C75 RID: 15477
		[DispId(408)]
		public virtual extern double StandardWidth { [LCIDConversion(0)] [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(408)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003C76 RID: 15478
		[TypeLibFunc(64)]
		[DispId(777)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DF6 RID: 7670
		// (get) Token: 0x06003C77 RID: 15479
		// (set) Token: 0x06003C78 RID: 15480
		[DispId(402)]
		public virtual extern bool TransitionFormEntry { [LCIDConversion(0)] [TypeLibFunc(1024)] [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [LCIDConversion(0)] [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DF7 RID: 7671
		// (get) Token: 0x06003C79 RID: 15481
		[DispId(108)]
		public virtual extern XlSheetType Type { [DispId(108)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DF8 RID: 7672
		// (get) Token: 0x06003C7A RID: 15482
		[DispId(412)]
		public virtual extern Range UsedRange { [LCIDConversion(0)] [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DF9 RID: 7673
		// (get) Token: 0x06003C7B RID: 15483
		[DispId(1418)]
		public virtual extern HPageBreaks HPageBreaks { [DispId(1418)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DFA RID: 7674
		// (get) Token: 0x06003C7C RID: 15484
		[DispId(1419)]
		public virtual extern VPageBreaks VPageBreaks { [DispId(1419)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DFB RID: 7675
		// (get) Token: 0x06003C7D RID: 15485
		[DispId(1434)]
		public virtual extern QueryTables QueryTables { [DispId(1434)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DFC RID: 7676
		// (get) Token: 0x06003C7E RID: 15486
		// (set) Token: 0x06003C7F RID: 15487
		[DispId(1435)]
		public virtual extern bool DisplayPageBreaks { [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DFD RID: 7677
		// (get) Token: 0x06003C80 RID: 15488
		[DispId(575)]
		public virtual extern Comments Comments { [DispId(575)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DFE RID: 7678
		// (get) Token: 0x06003C81 RID: 15489
		[DispId(1393)]
		public virtual extern Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C82 RID: 15490
		[DispId(1436)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClearCircles();

		// Token: 0x06003C83 RID: 15491
		[DispId(1437)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CircleInvalid();

		// Token: 0x17001DFF RID: 7679
		// (get) Token: 0x06003C84 RID: 15492
		// (set) Token: 0x06003C85 RID: 15493
		[DispId(648)]
		public virtual extern int _DisplayRightToLeft { [LCIDConversion(0)] [TypeLibFunc(1088)] [DispId(648)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1088)] [LCIDConversion(0)] [DispId(648)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E00 RID: 7680
		// (get) Token: 0x06003C86 RID: 15494
		[DispId(793)]
		public virtual extern AutoFilter AutoFilter { [DispId(793)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E01 RID: 7681
		// (get) Token: 0x06003C87 RID: 15495
		// (set) Token: 0x06003C88 RID: 15496
		[DispId(1774)]
		public virtual extern bool DisplayRightToLeft { [DispId(1774)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1774)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E02 RID: 7682
		// (get) Token: 0x06003C89 RID: 15497
		[DispId(1816)]
		public virtual extern Scripts Scripts { [DispId(1816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C8A RID: 15498
		[LCIDConversion(8)]
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06003C8B RID: 15499
		[TypeLibFunc(1088)]
		[DispId(1817)]
		[LCIDConversion(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreFinalYaa, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellScript);

		// Token: 0x17001E03 RID: 7683
		// (get) Token: 0x06003C8C RID: 15500
		[DispId(1041)]
		public virtual extern Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E04 RID: 7684
		// (get) Token: 0x06003C8D RID: 15501
		[DispId(2021)]
		public virtual extern MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C8E RID: 15502
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x17001E05 RID: 7685
		// (get) Token: 0x06003C8F RID: 15503
		[DispId(2030)]
		public virtual extern CustomProperties CustomProperties { [DispId(2030)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E06 RID: 7686
		// (get) Token: 0x06003C90 RID: 15504
		[DispId(2016)]
		public virtual extern SmartTags SmartTags { [DispId(2016)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E07 RID: 7687
		// (get) Token: 0x06003C91 RID: 15505
		[DispId(176)]
		public virtual extern Protection Protection { [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C92 RID: 15506
		[DispId(1928)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NoHTMLFormatting);

		// Token: 0x06003C93 RID: 15507
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowSorting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFiltering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowUsingPivotTables);

		// Token: 0x17001E08 RID: 7688
		// (get) Token: 0x06003C94 RID: 15508
		[DispId(2259)]
		public virtual extern ListObjects ListObjects { [DispId(2259)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003C95 RID: 15509
		[DispId(2260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range XmlDataQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);

		// Token: 0x06003C96 RID: 15510
		[DispId(2263)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range XmlMapQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06003C97 RID: 15511
		// (remove) Token: 0x06003C98 RID: 15512
		public virtual extern event DocEvents_SelectionChangeEventHandler SelectionChange;

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06003C99 RID: 15513
		// (remove) Token: 0x06003C9A RID: 15514
		public virtual extern event DocEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06003C9B RID: 15515
		// (remove) Token: 0x06003C9C RID: 15516
		public virtual extern event DocEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06003C9D RID: 15517
		// (remove) Token: 0x06003C9E RID: 15518
		public virtual extern event DocEvents_ActivateEventHandler DocEvents_Event_Activate;

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06003C9F RID: 15519
		// (remove) Token: 0x06003CA0 RID: 15520
		public virtual extern event DocEvents_DeactivateEventHandler Deactivate;

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06003CA1 RID: 15521
		// (remove) Token: 0x06003CA2 RID: 15522
		public virtual extern event DocEvents_CalculateEventHandler DocEvents_Event_Calculate;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06003CA3 RID: 15523
		// (remove) Token: 0x06003CA4 RID: 15524
		public virtual extern event DocEvents_ChangeEventHandler Change;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06003CA5 RID: 15525
		// (remove) Token: 0x06003CA6 RID: 15526
		public virtual extern event DocEvents_FollowHyperlinkEventHandler FollowHyperlink;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06003CA7 RID: 15527
		// (remove) Token: 0x06003CA8 RID: 15528
		public virtual extern event DocEvents_PivotTableUpdateEventHandler PivotTableUpdate;
	}
}
