using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000DB RID: 219
	[TypeLibType(4112)]
	[Guid("00020846-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IRange : IEnumerable
	{
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060003E1 RID: 993
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060003E2 RID: 994
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060003E3 RID: 995
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060003E4 RID: 996
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060003E5 RID: 997
		// (set) Token: 0x060003E6 RID: 998
		[DispId(1063)]
		object AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060003E7 RID: 999
		[DispId(236)]
		string Address { [LCIDConversion(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060003E8 RID: 1000
		[DispId(437)]
		string AddressLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060003E9 RID: 1001
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AdvancedFilter([In] XlFilterAction Action, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CriteriaRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyToRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Unique);

		// Token: 0x060003EA RID: 1002
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Names, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreRelativeAbsolute, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseRowColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitRow, [In] XlApplyNamesOrder Order = XlApplyNamesOrder.xlRowThenColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendLast);

		// Token: 0x060003EB RID: 1003
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyOutlineStyles();

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060003EC RID: 1004
		[DispId(568)]
		Areas Areas { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060003ED RID: 1005
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AutoComplete([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060003EE RID: 1006
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFill([MarshalAs(UnmanagedType.Interface)] [In] Range Destination, [In] XlAutoFillType Type = XlAutoFillType.xlFillDefault);

		// Token: 0x060003EF RID: 1007
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFilter([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria1, [In] XlAutoFilterOperator Operator = XlAutoFilterOperator.xlAnd, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object VisibleDropDown);

		// Token: 0x060003F0 RID: 1008
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFit();

		// Token: 0x060003F1 RID: 1009
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFormat([In] XlRangeAutoFormat Format = XlRangeAutoFormat.xlRangeAutoFormatClassic1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Number, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Alignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Border, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Pattern, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Width);

		// Token: 0x060003F2 RID: 1010
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoOutline();

		// Token: 0x060003F3 RID: 1011
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BorderAround([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LineStyle, [In] XlBorderWeight Weight = XlBorderWeight.xlThin, [In] XlColorIndex ColorIndex = XlColorIndex.xlColorIndexAutomatic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Color);

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060003F4 RID: 1012
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060003F5 RID: 1013
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Calculate();

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060003F6 RID: 1014
		[DispId(238)]
		Range Cells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060003F7 RID: 1015
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060003F8 RID: 1016
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x060003F9 RID: 1017
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x060003FA RID: 1018
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x060003FB RID: 1019
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060003FC RID: 1020
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearNotes();

		// Token: 0x060003FD RID: 1021
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearOutline();

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060003FE RID: 1022
		[DispId(240)]
		int Column { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060003FF RID: 1023
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ColumnDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000400 RID: 1024
		[DispId(241)]
		Range Columns { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000401 RID: 1025
		// (set) Token: 0x06000402 RID: 1026
		[DispId(242)]
		object ColumnWidth { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000403 RID: 1027
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Consolidate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sources, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TopRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LeftColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateLinks);

		// Token: 0x06000404 RID: 1028
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x06000405 RID: 1029
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CopyFromRecordset([MarshalAs(UnmanagedType.IUnknown)] [In] object Data, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxColumns);

		// Token: 0x06000406 RID: 1030
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000407 RID: 1031
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000408 RID: 1032
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right);

		// Token: 0x06000409 RID: 1033
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600040A RID: 1034
		[DispId(501)]
		Range CurrentArray { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600040B RID: 1035
		[DispId(243)]
		Range CurrentRegion { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600040C RID: 1036
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x0600040D RID: 1037
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DataSeries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [In] XlDataSeriesType Type = XlDataSeriesType.xlDataSeriesLinear, [In] XlDataSeriesDate Date = XlDataSeriesDate.xlDay, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Step, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Stop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Trend);

		// Token: 0x170001B0 RID: 432
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnIndex]
		{
			[LCIDConversion(2)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[TypeLibFunc(1024)]
			[LCIDConversion(2)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			[param: Optional]
			set;
		}

		// Token: 0x06000410 RID: 1040
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift);

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000411 RID: 1041
		[DispId(543)]
		Range Dependents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000412 RID: 1042
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DialogBox();

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000413 RID: 1043
		[DispId(545)]
		Range DirectDependents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000414 RID: 1044
		[DispId(546)]
		Range DirectPrecedents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000415 RID: 1045
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object EditionOptions([In] XlEditionType Type, [In] XlEditionOptionsOption Option, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reference, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance ChartSize = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000416 RID: 1046
		[DispId(500)]
		Range End { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000417 RID: 1047
		[DispId(246)]
		Range EntireColumn { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000418 RID: 1048
		[DispId(247)]
		Range EntireRow { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000419 RID: 1049
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillDown();

		// Token: 0x0600041A RID: 1050
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillLeft();

		// Token: 0x0600041B RID: 1051
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillRight();

		// Token: 0x0600041C RID: 1052
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillUp();

		// Token: 0x0600041D RID: 1053
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Find([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookIn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [In] XlSearchDirection SearchDirection = XlSearchDirection.xlNext, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat);

		// Token: 0x0600041E RID: 1054
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindNext([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x0600041F RID: 1055
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindPrevious([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000420 RID: 1056
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000421 RID: 1057
		// (set) Token: 0x06000422 RID: 1058
		[DispId(261)]
		object Formula { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000423 RID: 1059
		// (set) Token: 0x06000424 RID: 1060
		[DispId(586)]
		object FormulaArray { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000425 RID: 1061
		// (set) Token: 0x06000426 RID: 1062
		[DispId(1380)]
		XlFormulaLabel FormulaLabel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000427 RID: 1063
		// (set) Token: 0x06000428 RID: 1064
		[DispId(262)]
		object FormulaHidden { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000429 RID: 1065
		// (set) Token: 0x0600042A RID: 1066
		[DispId(263)]
		object FormulaLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600042B RID: 1067
		// (set) Token: 0x0600042C RID: 1068
		[DispId(264)]
		object FormulaR1C1 { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600042D RID: 1069
		// (set) Token: 0x0600042E RID: 1070
		[DispId(265)]
		object FormulaR1C1Local { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600042F RID: 1071
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FunctionWizard();

		// Token: 0x06000430 RID: 1072
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GoalSeek([MarshalAs(UnmanagedType.Struct)] [In] object Goal, [MarshalAs(UnmanagedType.Interface)] [In] Range ChangingCell);

		// Token: 0x06000431 RID: 1073
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Group([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object End, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object By, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Periods);

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000432 RID: 1074
		[DispId(266)]
		object HasArray { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000433 RID: 1075
		[DispId(267)]
		object HasFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000434 RID: 1076
		[DispId(123)]
		object Height { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000435 RID: 1077
		// (set) Token: 0x06000436 RID: 1078
		[DispId(268)]
		object Hidden { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000437 RID: 1079
		// (set) Token: 0x06000438 RID: 1080
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000439 RID: 1081
		// (set) Token: 0x0600043A RID: 1082
		[DispId(201)]
		object IndentLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600043B RID: 1083
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertIndent([In] int InsertAmount);

		// Token: 0x0600043C RID: 1084
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyOrigin);

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600043D RID: 1085
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600043E RID: 1086
		// (set) Token: 0x0600043F RID: 1087
		[DispId(170)]
		object Item { [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x06000440 RID: 1088
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Justify();

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000441 RID: 1089
		[DispId(127)]
		object Left { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000442 RID: 1090
		[DispId(1187)]
		int ListHeaderRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000443 RID: 1091
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ListNames();

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000444 RID: 1092
		[DispId(691)]
		XlLocationInTable LocationInTable { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000445 RID: 1093
		// (set) Token: 0x06000446 RID: 1094
		[DispId(269)]
		object Locked { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000447 RID: 1095
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Across);

		// Token: 0x06000448 RID: 1096
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnMerge();

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000449 RID: 1097
		[DispId(1385)]
		Range MergeArea { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600044A RID: 1098
		// (set) Token: 0x0600044B RID: 1099
		[DispId(208)]
		object MergeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600044C RID: 1100
		// (set) Token: 0x0600044D RID: 1101
		[DispId(110)]
		object Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600044E RID: 1102
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object NavigateArrow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TowardPrecedent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ArrowNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkNumber);

		// Token: 0x0600044F RID: 1103
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000450 RID: 1104
		[DispId(502)]
		Range Next { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000451 RID: 1105
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string NoteText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000452 RID: 1106
		// (set) Token: 0x06000453 RID: 1107
		[DispId(193)]
		object NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000454 RID: 1108
		// (set) Token: 0x06000455 RID: 1109
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000456 RID: 1110
		[DispId(254)]
		Range Offset { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000457 RID: 1111
		// (set) Token: 0x06000458 RID: 1112
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000459 RID: 1113
		// (set) Token: 0x0600045A RID: 1114
		[DispId(271)]
		object OutlineLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600045B RID: 1115
		// (set) Token: 0x0600045C RID: 1116
		[DispId(255)]
		int PageBreak { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600045D RID: 1117
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Parse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ParseLine, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x0600045E RID: 1118
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600045F RID: 1119
		[DispId(731)]
		PivotField PivotField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000460 RID: 1120
		[DispId(740)]
		PivotItem PivotItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000461 RID: 1121
		[DispId(716)]
		PivotTable PivotTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000462 RID: 1122
		[DispId(544)]
		Range Precedents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000463 RID: 1123
		[DispId(504)]
		object PrefixCharacter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000464 RID: 1124
		[DispId(503)]
		Range Previous { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000465 RID: 1125
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06000466 RID: 1126
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000467 RID: 1127
		[DispId(1386)]
		QueryTable QueryTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000468 RID: 1128
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000469 RID: 1129
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveSubtotal();

		// Token: 0x0600046A RID: 1130
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Replace([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] object Replacement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReplaceFormat);

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600046B RID: 1131
		[DispId(256)]
		Range Resize { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600046C RID: 1132
		[DispId(257)]
		int Row { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600046D RID: 1133
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range RowDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600046E RID: 1134
		// (set) Token: 0x0600046F RID: 1135
		[DispId(272)]
		object RowHeight { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000470 RID: 1136
		[DispId(258)]
		Range Rows { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000471 RID: 1137
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x06000472 RID: 1138
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x06000473 RID: 1139
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Show();

		// Token: 0x06000474 RID: 1140
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowDependents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000475 RID: 1141
		// (set) Token: 0x06000476 RID: 1142
		[DispId(585)]
		object ShowDetail { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000477 RID: 1143
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowErrors();

		// Token: 0x06000478 RID: 1144
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPrecedents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000479 RID: 1145
		// (set) Token: 0x0600047A RID: 1146
		[DispId(209)]
		object ShrinkToFit { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600047B RID: 1147
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x0600047C RID: 1148
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SortSpecial([In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600047D RID: 1149
		[DispId(916)]
		SoundNote SoundNote { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600047E RID: 1150
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range SpecialCells([In] XlCellType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value);

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600047F RID: 1151
		// (set) Token: 0x06000480 RID: 1152
		[DispId(260)]
		object Style { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000481 RID: 1153
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SubscribeTo([MarshalAs(UnmanagedType.BStr)] [In] string Edition, [In] XlSubscribeToFormat Format = XlSubscribeToFormat.xlSubscribeToText);

		// Token: 0x06000482 RID: 1154
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Subtotal([In] int GroupBy, [In] XlConsolidationFunction Function, [MarshalAs(UnmanagedType.Struct)] [In] object TotalList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageBreaks, [In] XlSummaryRow SummaryBelowData = XlSummaryRow.xlSummaryBelow);

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000483 RID: 1155
		[DispId(273)]
		object Summary { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000484 RID: 1156
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Table([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowInput, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnInput);

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000485 RID: 1157
		[DispId(138)]
		object Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000486 RID: 1158
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object TextToColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [In] XlTextParsingType DataType = XlTextParsingType.xlDelimited, [In] XlTextQualifier TextQualifier = XlTextQualifier.xlTextQualifierDoubleQuote, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConsecutiveDelimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tab, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Semicolon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comma, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Space, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Other, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OtherChar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FieldInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DecimalSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ThousandsSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TrailingMinusNumbers);

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000487 RID: 1159
		[DispId(126)]
		object Top { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000488 RID: 1160
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Ungroup();

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000489 RID: 1161
		// (set) Token: 0x0600048A RID: 1162
		[DispId(274)]
		object UseStandardHeight { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600048B RID: 1163
		// (set) Token: 0x0600048C RID: 1164
		[DispId(275)]
		object UseStandardWidth { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600048D RID: 1165
		[DispId(1387)]
		Validation Validation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600048E RID: 1166
		// (set) Token: 0x0600048F RID: 1167
		[DispId(6)]
		object Value { [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000490 RID: 1168
		// (set) Token: 0x06000491 RID: 1169
		[DispId(1388)]
		object Value2 { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000492 RID: 1170
		// (set) Token: 0x06000493 RID: 1171
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000494 RID: 1172
		[DispId(122)]
		object Width { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000495 RID: 1173
		[DispId(348)]
		Worksheet Worksheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000496 RID: 1174
		// (set) Token: 0x06000497 RID: 1175
		[DispId(276)]
		object WrapText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000498 RID: 1176
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment AddComment([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text);

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000499 RID: 1177
		[DispId(910)]
		Comment Comment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600049A RID: 1178
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearComments();

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600049B RID: 1179
		[DispId(1391)]
		Phonetic Phonetic { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600049C RID: 1180
		[DispId(1392)]
		FormatConditions FormatConditions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600049D RID: 1181
		// (set) Token: 0x0600049E RID: 1182
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600049F RID: 1183
		[DispId(1393)]
		Hyperlinks Hyperlinks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060004A0 RID: 1184
		[DispId(1811)]
		Phonetics Phonetics { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004A1 RID: 1185
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPhonetic();

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060004A2 RID: 1186
		// (set) Token: 0x060004A3 RID: 1187
		[DispId(1813)]
		string ID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060004A4 RID: 1188
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060004A5 RID: 1189
		[DispId(2013)]
		PivotCell PivotCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004A6 RID: 1190
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dirty();

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060004A7 RID: 1191
		[DispId(2015)]
		Errors Errors { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060004A8 RID: 1192
		[DispId(2016)]
		SmartTags SmartTags { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004A9 RID: 1193
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakFormulas);

		// Token: 0x060004AA RID: 1194
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060004AB RID: 1195
		[DispId(2020)]
		bool AllowEdit { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060004AC RID: 1196
		[DispId(2257)]
		ListObject ListObject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060004AD RID: 1197
		[DispId(2258)]
		XPath XPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
