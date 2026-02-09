using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Excel
{
	// Token: 0x020002ED RID: 749
	[ComSourceInterfaces("Excel.WorkbookEvents\0\0")]
	[Guid("00020819-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class WorkbookClass : _Workbook, Workbook, WorkbookEvents_Event
	{
		// Token: 0x06003D00 RID: 15616
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern WorkbookClass();

		// Token: 0x17001E2C RID: 7724
		// (get) Token: 0x06003D01 RID: 15617
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E2D RID: 7725
		// (get) Token: 0x06003D02 RID: 15618
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E2E RID: 7726
		// (get) Token: 0x06003D03 RID: 15619
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E2F RID: 7727
		// (get) Token: 0x06003D04 RID: 15620
		// (set) Token: 0x06003D05 RID: 15621
		[DispId(1441)]
		public virtual extern bool AcceptLabelsInFormulas { [DispId(1441)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1441)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D06 RID: 15622
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x17001E30 RID: 7728
		// (get) Token: 0x06003D07 RID: 15623
		[DispId(183)]
		public virtual extern Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E31 RID: 7729
		// (get) Token: 0x06003D08 RID: 15624
		[DispId(307)]
		public virtual extern object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E32 RID: 7730
		// (get) Token: 0x06003D09 RID: 15625
		// (set) Token: 0x06003D0A RID: 15626
		[DispId(574)]
		public virtual extern string Author { [DispId(574)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(574)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E33 RID: 7731
		// (get) Token: 0x06003D0B RID: 15627
		// (set) Token: 0x06003D0C RID: 15628
		[DispId(1442)]
		public virtual extern int AutoUpdateFrequency { [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E34 RID: 7732
		// (get) Token: 0x06003D0D RID: 15629
		// (set) Token: 0x06003D0E RID: 15630
		[DispId(1443)]
		public virtual extern bool AutoUpdateSaveChanges { [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E35 RID: 7733
		// (get) Token: 0x06003D0F RID: 15631
		// (set) Token: 0x06003D10 RID: 15632
		[DispId(1444)]
		public virtual extern int ChangeHistoryDuration { [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E36 RID: 7734
		// (get) Token: 0x06003D11 RID: 15633
		[DispId(1176)]
		public virtual extern object BuiltinDocumentProperties { [DispId(1176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003D12 RID: 15634
		[LCIDConversion(3)]
		[DispId(989)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileAccess([In] XlFileAccess Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Notify);

		// Token: 0x06003D13 RID: 15635
		[DispId(802)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] XlLinkType Type = XlLinkType.xlLinkTypeExcelLinks);

		// Token: 0x17001E37 RID: 7735
		// (get) Token: 0x06003D14 RID: 15636
		[DispId(121)]
		public virtual extern Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003D15 RID: 15637
		[LCIDConversion(3)]
		[DispId(277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x17001E38 RID: 7736
		// (get) Token: 0x06003D16 RID: 15638
		[DispId(1373)]
		public virtual extern string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E39 RID: 7737
		// (get) Token: 0x06003D17 RID: 15639
		// (set) Token: 0x06003D18 RID: 15640
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E3A RID: 7738
		// (get) Token: 0x06003D19 RID: 15641
		// (set) Token: 0x06003D1A RID: 15642
		[DispId(286)]
		public virtual extern object Colors { [DispId(286)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(286)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001E3B RID: 7739
		// (get) Token: 0x06003D1B RID: 15643
		[DispId(1439)]
		public virtual extern CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E3C RID: 7740
		// (get) Token: 0x06003D1C RID: 15644
		// (set) Token: 0x06003D1D RID: 15645
		[DispId(575)]
		public virtual extern string Comments { [TypeLibFunc(64)] [DispId(575)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(575)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E3D RID: 7741
		// (get) Token: 0x06003D1E RID: 15646
		// (set) Token: 0x06003D1F RID: 15647
		[DispId(1175)]
		public virtual extern XlSaveConflictResolution ConflictResolution { [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E3E RID: 7742
		// (get) Token: 0x06003D20 RID: 15648
		[DispId(1190)]
		public virtual extern object Container { [DispId(1190)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E3F RID: 7743
		// (get) Token: 0x06003D21 RID: 15649
		[DispId(287)]
		public virtual extern bool CreateBackup { [LCIDConversion(0)] [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E40 RID: 7744
		// (get) Token: 0x06003D22 RID: 15650
		[DispId(1177)]
		public virtual extern object CustomDocumentProperties { [DispId(1177)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E41 RID: 7745
		// (get) Token: 0x06003D23 RID: 15651
		// (set) Token: 0x06003D24 RID: 15652
		[DispId(403)]
		public virtual extern bool Date1904 { [DispId(403)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(403)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D25 RID: 15653
		[LCIDConversion(1)]
		[DispId(397)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteNumberFormat([MarshalAs(UnmanagedType.BStr)] [In] string NumberFormat);

		// Token: 0x17001E42 RID: 7746
		// (get) Token: 0x06003D26 RID: 15654
		[DispId(764)]
		public virtual extern Sheets DialogSheets { [TypeLibFunc(64)] [DispId(764)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E43 RID: 7747
		// (get) Token: 0x06003D27 RID: 15655
		// (set) Token: 0x06003D28 RID: 15656
		[DispId(404)]
		public virtual extern XlDisplayDrawingObjects DisplayDrawingObjects { [DispId(404)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D29 RID: 15657
		[DispId(1168)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool ExclusiveAccess();

		// Token: 0x17001E44 RID: 7748
		// (get) Token: 0x06003D2A RID: 15658
		[DispId(288)]
		public virtual extern XlFileFormat FileFormat { [DispId(288)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003D2B RID: 15659
		[LCIDConversion(0)]
		[DispId(973)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ForwardMailer();

		// Token: 0x17001E45 RID: 7749
		// (get) Token: 0x06003D2C RID: 15660
		[DispId(289)]
		public virtual extern string FullName { [LCIDConversion(0)] [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E46 RID: 7750
		// (get) Token: 0x06003D2D RID: 15661
		// (set) Token: 0x06003D2E RID: 15662
		[DispId(976)]
		public virtual extern bool HasMailer { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(976)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(976)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E47 RID: 7751
		// (get) Token: 0x06003D2F RID: 15663
		[DispId(290)]
		public virtual extern bool HasPassword { [LCIDConversion(0)] [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E48 RID: 7752
		// (get) Token: 0x06003D30 RID: 15664
		// (set) Token: 0x06003D31 RID: 15665
		[DispId(950)]
		public virtual extern bool HasRoutingSlip { [LCIDConversion(0)] [DispId(950)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(950)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E49 RID: 7753
		// (get) Token: 0x06003D32 RID: 15666
		// (set) Token: 0x06003D33 RID: 15667
		[DispId(1445)]
		public virtual extern bool IsAddin { [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E4A RID: 7754
		// (get) Token: 0x06003D34 RID: 15668
		// (set) Token: 0x06003D35 RID: 15669
		[DispId(577)]
		public virtual extern string Keywords { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(577)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(577)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003D36 RID: 15670
		[DispId(807)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object LinkInfo([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkInfo LinkInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EditionRef);

		// Token: 0x06003D37 RID: 15671
		[LCIDConversion(1)]
		[DispId(808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object LinkSources([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17001E4B RID: 7755
		// (get) Token: 0x06003D38 RID: 15672
		[DispId(979)]
		public virtual extern Mailer Mailer { [DispId(979)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003D39 RID: 15673
		[DispId(1446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MergeWorkbook([MarshalAs(UnmanagedType.Struct)] [In] object Filename);

		// Token: 0x17001E4C RID: 7756
		// (get) Token: 0x06003D3A RID: 15674
		[DispId(582)]
		public virtual extern Sheets Modules { [TypeLibFunc(64)] [DispId(582)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E4D RID: 7757
		// (get) Token: 0x06003D3B RID: 15675
		[DispId(1169)]
		public virtual extern bool MultiUserEditing { [LCIDConversion(0)] [DispId(1169)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E4E RID: 7758
		// (get) Token: 0x06003D3C RID: 15676
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E4F RID: 7759
		// (get) Token: 0x06003D3D RID: 15677
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003D3E RID: 15678
		[LCIDConversion(0)]
		[DispId(280)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x17001E50 RID: 7760
		// (get) Token: 0x06003D3F RID: 15679
		// (set) Token: 0x06003D40 RID: 15680
		[DispId(1178)]
		public virtual extern string OnSave { [DispId(1178)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1178)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E51 RID: 7761
		// (get) Token: 0x06003D41 RID: 15681
		// (set) Token: 0x06003D42 RID: 15682
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E52 RID: 7762
		// (get) Token: 0x06003D43 RID: 15683
		// (set) Token: 0x06003D44 RID: 15684
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1081)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003D45 RID: 15685
		[LCIDConversion(3)]
		[DispId(803)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenLinks([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17001E53 RID: 7763
		// (get) Token: 0x06003D46 RID: 15686
		[DispId(291)]
		public virtual extern string Path { [DispId(291)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E54 RID: 7764
		// (get) Token: 0x06003D47 RID: 15687
		// (set) Token: 0x06003D48 RID: 15688
		[DispId(1447)]
		public virtual extern bool PersonalViewListSettings { [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E55 RID: 7765
		// (get) Token: 0x06003D49 RID: 15689
		// (set) Token: 0x06003D4A RID: 15690
		[DispId(1448)]
		public virtual extern bool PersonalViewPrintSettings { [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D4B RID: 15691
		[DispId(1449)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern PivotCaches PivotCaches();

		// Token: 0x06003D4C RID: 15692
		[LCIDConversion(1)]
		[DispId(1166)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Post([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DestName);

		// Token: 0x17001E56 RID: 7766
		// (get) Token: 0x06003D4D RID: 15693
		// (set) Token: 0x06003D4E RID: 15694
		[DispId(405)]
		public virtual extern bool PrecisionAsDisplayed { [DispId(405)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D4F RID: 15695
		[TypeLibFunc(1088)]
		[DispId(905)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06003D50 RID: 15696
		[DispId(281)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06003D51 RID: 15697
		[TypeLibFunc(1088)]
		[DispId(282)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x06003D52 RID: 15698
		[DispId(1450)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ProtectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x17001E57 RID: 7767
		// (get) Token: 0x06003D53 RID: 15699
		[DispId(588)]
		public virtual extern bool ProtectStructure { [DispId(588)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E58 RID: 7768
		// (get) Token: 0x06003D54 RID: 15700
		[DispId(295)]
		public virtual extern bool ProtectWindows { [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E59 RID: 7769
		// (get) Token: 0x06003D55 RID: 15701
		[DispId(296)]
		public virtual extern bool ReadOnly { [DispId(296)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E5A RID: 7770
		// (get) Token: 0x06003D56 RID: 15702
		[DispId(297)]
		public virtual extern bool _ReadOnlyRecommended { [TypeLibFunc(1088)] [LCIDConversion(0)] [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003D57 RID: 15703
		[DispId(1452)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RefreshAll();

		// Token: 0x06003D58 RID: 15704
		[DispId(977)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reply();

		// Token: 0x06003D59 RID: 15705
		[DispId(978)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyAll();

		// Token: 0x06003D5A RID: 15706
		[DispId(1453)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveUser([In] int Index);

		// Token: 0x17001E5B RID: 7771
		// (get) Token: 0x06003D5B RID: 15707
		[DispId(1172)]
		public virtual extern int RevisionNumber { [DispId(1172)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003D5C RID: 15708
		[DispId(946)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Route();

		// Token: 0x17001E5C RID: 7772
		// (get) Token: 0x06003D5D RID: 15709
		[DispId(951)]
		public virtual extern bool Routed { [LCIDConversion(0)] [DispId(951)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E5D RID: 7773
		// (get) Token: 0x06003D5E RID: 15710
		[DispId(949)]
		public virtual extern RoutingSlip RoutingSlip { [DispId(949)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003D5F RID: 15711
		[DispId(634)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunAutoMacros([In] XlRunAutoMacro Which);

		// Token: 0x06003D60 RID: 15712
		[LCIDConversion(0)]
		[DispId(283)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save();

		// Token: 0x06003D61 RID: 15713
		[DispId(284)]
		[TypeLibFunc(1088)]
		[LCIDConversion(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06003D62 RID: 15714
		[DispId(175)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveCopyAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x17001E5E RID: 7774
		// (get) Token: 0x06003D63 RID: 15715
		// (set) Token: 0x06003D64 RID: 15716
		[DispId(298)]
		public virtual extern bool Saved { [LCIDConversion(0)] [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(298)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E5F RID: 7775
		// (get) Token: 0x06003D65 RID: 15717
		// (set) Token: 0x06003D66 RID: 15718
		[DispId(406)]
		public virtual extern bool SaveLinkValues { [DispId(406)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D67 RID: 15719
		[DispId(947)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMail([MarshalAs(UnmanagedType.Struct)] [In] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReturnReceipt);

		// Token: 0x06003D68 RID: 15720
		[DispId(980)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [In] XlPriority Priority = XlPriority.xlPriorityNormal);

		// Token: 0x06003D69 RID: 15721
		[DispId(809)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetLinkOnData([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Procedure);

		// Token: 0x17001E60 RID: 7776
		// (get) Token: 0x06003D6A RID: 15722
		[DispId(485)]
		public virtual extern Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E61 RID: 7777
		// (get) Token: 0x06003D6B RID: 15723
		// (set) Token: 0x06003D6C RID: 15724
		[DispId(1171)]
		public virtual extern bool ShowConflictHistory { [LCIDConversion(0)] [DispId(1171)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1171)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E62 RID: 7778
		// (get) Token: 0x06003D6D RID: 15725
		[DispId(493)]
		public virtual extern Styles Styles { [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E63 RID: 7779
		// (get) Token: 0x06003D6E RID: 15726
		// (set) Token: 0x06003D6F RID: 15727
		[DispId(953)]
		public virtual extern string Subject { [DispId(953)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(953)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E64 RID: 7780
		// (get) Token: 0x06003D70 RID: 15728
		// (set) Token: 0x06003D71 RID: 15729
		[DispId(199)]
		public virtual extern string Title { [DispId(199)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(199)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003D72 RID: 15730
		[LCIDConversion(1)]
		[DispId(285)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06003D73 RID: 15731
		[DispId(1455)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnprotectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x06003D74 RID: 15732
		[DispId(995)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateFromFile();

		// Token: 0x06003D75 RID: 15733
		[LCIDConversion(2)]
		[DispId(804)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateLink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17001E65 RID: 7781
		// (get) Token: 0x06003D76 RID: 15734
		// (set) Token: 0x06003D77 RID: 15735
		[DispId(411)]
		public virtual extern bool UpdateRemoteReferences { [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E66 RID: 7782
		// (get) Token: 0x06003D78 RID: 15736
		// (set) Token: 0x06003D79 RID: 15737
		[DispId(1210)]
		public virtual extern bool UserControl { [DispId(1210)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E67 RID: 7783
		// (get) Token: 0x06003D7A RID: 15738
		[DispId(1173)]
		public virtual extern object UserStatus { [DispId(1173)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001E68 RID: 7784
		// (get) Token: 0x06003D7B RID: 15739
		[DispId(1456)]
		public virtual extern CustomViews CustomViews { [DispId(1456)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E69 RID: 7785
		// (get) Token: 0x06003D7C RID: 15740
		[DispId(430)]
		public virtual extern Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E6A RID: 7786
		// (get) Token: 0x06003D7D RID: 15741
		[DispId(494)]
		public virtual extern Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E6B RID: 7787
		// (get) Token: 0x06003D7E RID: 15742
		[DispId(299)]
		public virtual extern bool WriteReserved { [LCIDConversion(0)] [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E6C RID: 7788
		// (get) Token: 0x06003D7F RID: 15743
		[DispId(300)]
		public virtual extern string WriteReservedBy { [LCIDConversion(0)] [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E6D RID: 7789
		// (get) Token: 0x06003D80 RID: 15744
		[DispId(581)]
		public virtual extern Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E6E RID: 7790
		// (get) Token: 0x06003D81 RID: 15745
		[DispId(579)]
		public virtual extern Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E6F RID: 7791
		// (get) Token: 0x06003D82 RID: 15746
		// (set) Token: 0x06003D83 RID: 15747
		[DispId(1457)]
		public virtual extern bool TemplateRemoveExtData { [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D84 RID: 15748
		[DispId(1458)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void HighlightChangesOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x17001E70 RID: 7792
		// (get) Token: 0x06003D85 RID: 15749
		// (set) Token: 0x06003D86 RID: 15750
		[DispId(1461)]
		public virtual extern bool HighlightChangesOnScreen { [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E71 RID: 7793
		// (get) Token: 0x06003D87 RID: 15751
		// (set) Token: 0x06003D88 RID: 15752
		[DispId(1462)]
		public virtual extern bool KeepChangeHistory { [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E72 RID: 7794
		// (get) Token: 0x06003D89 RID: 15753
		// (set) Token: 0x06003D8A RID: 15754
		[DispId(1463)]
		public virtual extern bool ListChangesOnNewSheet { [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003D8B RID: 15755
		[DispId(1464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PurgeChangeHistoryNow([In] int Days, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x06003D8C RID: 15756
		[DispId(1466)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AcceptAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x06003D8D RID: 15757
		[DispId(1467)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RejectAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x06003D8E RID: 15758
		[LCIDConversion(16)]
		[DispId(684)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x06003D8F RID: 15759
		[DispId(1468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetColors();

		// Token: 0x17001E73 RID: 7795
		// (get) Token: 0x06003D90 RID: 15760
		[DispId(1469)]
		public virtual extern VBProject VBProject { [DispId(1469)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003D91 RID: 15761
		[DispId(1470)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FollowHyperlink([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HeaderInfo);

		// Token: 0x06003D92 RID: 15762
		[DispId(1476)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddToFavorites();

		// Token: 0x17001E74 RID: 7796
		// (get) Token: 0x06003D93 RID: 15763
		[DispId(1769)]
		public virtual extern bool IsInplace { [DispId(1769)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003D94 RID: 15764
		[DispId(1772)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06003D95 RID: 15765
		[DispId(1818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void WebPagePreview();

		// Token: 0x17001E75 RID: 7797
		// (get) Token: 0x06003D96 RID: 15766
		[DispId(1819)]
		public virtual extern PublishObjects PublishObjects { [DispId(1819)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E76 RID: 7798
		// (get) Token: 0x06003D97 RID: 15767
		[DispId(1820)]
		public virtual extern WebOptions WebOptions { [DispId(1820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003D98 RID: 15768
		[DispId(1821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x17001E77 RID: 7799
		// (get) Token: 0x06003D99 RID: 15769
		[DispId(1823)]
		public virtual extern HTMLProject HTMLProject { [DispId(1823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E78 RID: 7800
		// (get) Token: 0x06003D9A RID: 15770
		// (set) Token: 0x06003D9B RID: 15771
		[DispId(1824)]
		public virtual extern bool EnvelopeVisible { [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E79 RID: 7801
		// (get) Token: 0x06003D9C RID: 15772
		[DispId(1806)]
		public virtual extern int CalculationVersion { [DispId(1806)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003D9D RID: 15773
		[DispId(2044)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy17([In] int calcid);

		// Token: 0x06003D9E RID: 15774
		[TypeLibFunc(64)]
		[DispId(1826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x17001E7A RID: 7802
		// (get) Token: 0x06003D9F RID: 15775
		[DispId(1828)]
		public virtual extern bool VBASigned { [DispId(1828)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E7B RID: 7803
		// (get) Token: 0x06003DA0 RID: 15776
		// (set) Token: 0x06003DA1 RID: 15777
		[DispId(2046)]
		public virtual extern bool ShowPivotTableFieldList { [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E7C RID: 7804
		// (get) Token: 0x06003DA2 RID: 15778
		// (set) Token: 0x06003DA3 RID: 15779
		[DispId(864)]
		public virtual extern XlUpdateLinks UpdateLinks { [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003DA4 RID: 15780
		[DispId(2047)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BreakLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkType Type);

		// Token: 0x06003DA5 RID: 15781
		[DispId(2048)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy16();

		// Token: 0x06003DA6 RID: 15782
		[LCIDConversion(12)]
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x17001E7D RID: 7805
		// (get) Token: 0x06003DA7 RID: 15783
		// (set) Token: 0x06003DA8 RID: 15784
		[DispId(2049)]
		public virtual extern bool EnableAutoRecover { [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E7E RID: 7806
		// (get) Token: 0x06003DA9 RID: 15785
		// (set) Token: 0x06003DAA RID: 15786
		[DispId(2050)]
		public virtual extern bool RemovePersonalInformation { [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E7F RID: 7807
		// (get) Token: 0x06003DAB RID: 15787
		[DispId(1927)]
		public virtual extern string FullNameURLEncoded { [DispId(1927)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003DAC RID: 15788
		[DispId(2051)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIn([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MakePublic);

		// Token: 0x06003DAD RID: 15789
		[DispId(2053)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CanCheckIn();

		// Token: 0x06003DAE RID: 15790
		[DispId(2054)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendForReview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAttachment);

		// Token: 0x06003DAF RID: 15791
		[DispId(2057)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyWithChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x06003DB0 RID: 15792
		[DispId(2058)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EndReview();

		// Token: 0x17001E80 RID: 7808
		// (get) Token: 0x06003DB1 RID: 15793
		// (set) Token: 0x06003DB2 RID: 15794
		[DispId(429)]
		public virtual extern string Password { [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E81 RID: 7809
		// (get) Token: 0x06003DB3 RID: 15795
		// (set) Token: 0x06003DB4 RID: 15796
		[DispId(1128)]
		public virtual extern string WritePassword { [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E82 RID: 7810
		// (get) Token: 0x06003DB5 RID: 15797
		[DispId(2059)]
		public virtual extern string PasswordEncryptionProvider { [DispId(2059)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E83 RID: 7811
		// (get) Token: 0x06003DB6 RID: 15798
		[DispId(2060)]
		public virtual extern string PasswordEncryptionAlgorithm { [DispId(2060)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E84 RID: 7812
		// (get) Token: 0x06003DB7 RID: 15799
		[DispId(2061)]
		public virtual extern int PasswordEncryptionKeyLength { [DispId(2061)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003DB8 RID: 15800
		[DispId(2062)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetPasswordEncryptionOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionProvider, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionAlgorithm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionKeyLength, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionFileProperties);

		// Token: 0x17001E85 RID: 7813
		// (get) Token: 0x06003DB9 RID: 15801
		[DispId(2063)]
		public virtual extern bool PasswordEncryptionFileProperties { [DispId(2063)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E86 RID: 7814
		// (get) Token: 0x06003DBA RID: 15802
		// (set) Token: 0x06003DBB RID: 15803
		[DispId(2005)]
		public virtual extern bool ReadOnlyRecommended { [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003DBC RID: 15804
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x17001E87 RID: 7815
		// (get) Token: 0x06003DBD RID: 15805
		[DispId(2064)]
		public virtual extern SmartTagOptions SmartTagOptions { [DispId(2064)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003DBE RID: 15806
		[DispId(2065)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecheckSmartTags();

		// Token: 0x17001E88 RID: 7816
		// (get) Token: 0x06003DBF RID: 15807
		[DispId(2264)]
		public virtual extern Permission Permission { [DispId(2264)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E89 RID: 7817
		// (get) Token: 0x06003DC0 RID: 15808
		[DispId(2265)]
		public virtual extern SharedWorkspace SharedWorkspace { [DispId(2265)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E8A RID: 7818
		// (get) Token: 0x06003DC1 RID: 15809
		[DispId(2266)]
		public virtual extern Sync Sync { [DispId(2266)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003DC2 RID: 15810
		[DispId(2267)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFaxOverInternet([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x17001E8B RID: 7819
		// (get) Token: 0x06003DC3 RID: 15811
		[DispId(2268)]
		public virtual extern XmlNamespaces XmlNamespaces { [DispId(2268)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E8C RID: 7820
		// (get) Token: 0x06003DC4 RID: 15812
		[DispId(2269)]
		public virtual extern XmlMaps XmlMaps { [DispId(2269)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003DC5 RID: 15813
		[DispId(2270)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern XlXmlImportResult XmlImport([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x17001E8D RID: 7821
		// (get) Token: 0x06003DC6 RID: 15814
		[DispId(2273)]
		public virtual extern SmartDocument SmartDocument { [DispId(2273)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E8E RID: 7822
		// (get) Token: 0x06003DC7 RID: 15815
		[DispId(2274)]
		public virtual extern DocumentLibraryVersions DocumentLibraryVersions { [DispId(2274)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E8F RID: 7823
		// (get) Token: 0x06003DC8 RID: 15816
		// (set) Token: 0x06003DC9 RID: 15817
		[DispId(2275)]
		public virtual extern bool InactiveListBorderVisible { [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E90 RID: 7824
		// (get) Token: 0x06003DCA RID: 15818
		// (set) Token: 0x06003DCB RID: 15819
		[DispId(2276)]
		public virtual extern bool DisplayInkComments { [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003DCC RID: 15820
		[DispId(2277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern XlXmlImportResult XmlImportXml([MarshalAs(UnmanagedType.BStr)] [In] string Data, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x06003DCD RID: 15821
		[DispId(2278)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAsXMLData([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map);

		// Token: 0x06003DCE RID: 15822
		[DispId(2279)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleFormsDesign();

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06003DCF RID: 15823
		// (remove) Token: 0x06003DD0 RID: 15824
		public virtual extern event WorkbookEvents_OpenEventHandler Open;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06003DD1 RID: 15825
		// (remove) Token: 0x06003DD2 RID: 15826
		public virtual extern event WorkbookEvents_ActivateEventHandler WorkbookEvents_Event_Activate;

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06003DD3 RID: 15827
		// (remove) Token: 0x06003DD4 RID: 15828
		public virtual extern event WorkbookEvents_DeactivateEventHandler Deactivate;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06003DD5 RID: 15829
		// (remove) Token: 0x06003DD6 RID: 15830
		public virtual extern event WorkbookEvents_BeforeCloseEventHandler BeforeClose;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06003DD7 RID: 15831
		// (remove) Token: 0x06003DD8 RID: 15832
		public virtual extern event WorkbookEvents_BeforeSaveEventHandler BeforeSave;

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06003DD9 RID: 15833
		// (remove) Token: 0x06003DDA RID: 15834
		public virtual extern event WorkbookEvents_BeforePrintEventHandler BeforePrint;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06003DDB RID: 15835
		// (remove) Token: 0x06003DDC RID: 15836
		public virtual extern event WorkbookEvents_NewSheetEventHandler NewSheet;

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06003DDD RID: 15837
		// (remove) Token: 0x06003DDE RID: 15838
		public virtual extern event WorkbookEvents_AddinInstallEventHandler AddinInstall;

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x06003DDF RID: 15839
		// (remove) Token: 0x06003DE0 RID: 15840
		public virtual extern event WorkbookEvents_AddinUninstallEventHandler AddinUninstall;

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x06003DE1 RID: 15841
		// (remove) Token: 0x06003DE2 RID: 15842
		public virtual extern event WorkbookEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06003DE3 RID: 15843
		// (remove) Token: 0x06003DE4 RID: 15844
		public virtual extern event WorkbookEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06003DE5 RID: 15845
		// (remove) Token: 0x06003DE6 RID: 15846
		public virtual extern event WorkbookEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06003DE7 RID: 15847
		// (remove) Token: 0x06003DE8 RID: 15848
		public virtual extern event WorkbookEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x06003DE9 RID: 15849
		// (remove) Token: 0x06003DEA RID: 15850
		public virtual extern event WorkbookEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x06003DEB RID: 15851
		// (remove) Token: 0x06003DEC RID: 15852
		public virtual extern event WorkbookEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06003DED RID: 15853
		// (remove) Token: 0x06003DEE RID: 15854
		public virtual extern event WorkbookEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06003DEF RID: 15855
		// (remove) Token: 0x06003DF0 RID: 15856
		public virtual extern event WorkbookEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06003DF1 RID: 15857
		// (remove) Token: 0x06003DF2 RID: 15858
		public virtual extern event WorkbookEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x06003DF3 RID: 15859
		// (remove) Token: 0x06003DF4 RID: 15860
		public virtual extern event WorkbookEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06003DF5 RID: 15861
		// (remove) Token: 0x06003DF6 RID: 15862
		public virtual extern event WorkbookEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06003DF7 RID: 15863
		// (remove) Token: 0x06003DF8 RID: 15864
		public virtual extern event WorkbookEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06003DF9 RID: 15865
		// (remove) Token: 0x06003DFA RID: 15866
		public virtual extern event WorkbookEvents_PivotTableCloseConnectionEventHandler PivotTableCloseConnection;

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06003DFB RID: 15867
		// (remove) Token: 0x06003DFC RID: 15868
		public virtual extern event WorkbookEvents_PivotTableOpenConnectionEventHandler PivotTableOpenConnection;

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06003DFD RID: 15869
		// (remove) Token: 0x06003DFE RID: 15870
		public virtual extern event WorkbookEvents_SyncEventHandler WorkbookEvents_Event_Sync;

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06003DFF RID: 15871
		// (remove) Token: 0x06003E00 RID: 15872
		public virtual extern event WorkbookEvents_BeforeXmlImportEventHandler BeforeXmlImport;

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x06003E01 RID: 15873
		// (remove) Token: 0x06003E02 RID: 15874
		public virtual extern event WorkbookEvents_AfterXmlImportEventHandler AfterXmlImport;

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x06003E03 RID: 15875
		// (remove) Token: 0x06003E04 RID: 15876
		public virtual extern event WorkbookEvents_BeforeXmlExportEventHandler BeforeXmlExport;

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06003E05 RID: 15877
		// (remove) Token: 0x06003E06 RID: 15878
		public virtual extern event WorkbookEvents_AfterXmlExportEventHandler AfterXmlExport;
	}
}
