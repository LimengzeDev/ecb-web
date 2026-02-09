using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001CA RID: 458
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00020846-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Range
	{
		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06002047 RID: 8263
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06002048 RID: 8264
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06002049 RID: 8265
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600204A RID: 8266
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x0600204B RID: 8267
		// (set) Token: 0x0600204C RID: 8268
		[DispId(1063)]
		object AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x0600204D RID: 8269
		[DispId(236)]
		string Address { [DispId(236)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x0600204E RID: 8270
		[DispId(437)]
		string AddressLocal { [DispId(437)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600204F RID: 8271
		[DispId(876)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AdvancedFilter([In] XlFilterAction Action, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CriteriaRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyToRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Unique);

		// Token: 0x06002050 RID: 8272
		[DispId(441)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Names, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreRelativeAbsolute, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseRowColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitRow, [In] XlApplyNamesOrder Order = XlApplyNamesOrder.xlRowThenColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendLast);

		// Token: 0x06002051 RID: 8273
		[DispId(448)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyOutlineStyles();

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06002052 RID: 8274
		[DispId(568)]
		Areas Areas { [DispId(568)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002053 RID: 8275
		[DispId(1185)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AutoComplete([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06002054 RID: 8276
		[DispId(449)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFill([MarshalAs(UnmanagedType.Interface)] [In] Range Destination, [In] XlAutoFillType Type = XlAutoFillType.xlFillDefault);

		// Token: 0x06002055 RID: 8277
		[DispId(793)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFilter([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria1, [In] XlAutoFilterOperator Operator = XlAutoFilterOperator.xlAnd, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object VisibleDropDown);

		// Token: 0x06002056 RID: 8278
		[DispId(237)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFit();

		// Token: 0x06002057 RID: 8279
		[DispId(114)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFormat([In] XlRangeAutoFormat Format = XlRangeAutoFormat.xlRangeAutoFormatClassic1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Number, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Alignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Border, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Pattern, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Width);

		// Token: 0x06002058 RID: 8280
		[DispId(1036)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoOutline();

		// Token: 0x06002059 RID: 8281
		[DispId(1067)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BorderAround([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LineStyle, [In] XlBorderWeight Weight = XlBorderWeight.xlThin, [In] XlColorIndex ColorIndex = XlColorIndex.xlColorIndexAutomatic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Color);

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x0600205A RID: 8282
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600205B RID: 8283
		[DispId(279)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Calculate();

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x0600205C RID: 8284
		[DispId(238)]
		Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x0600205D RID: 8285
		[DispId(603)]
		Characters Characters { [DispId(603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600205E RID: 8286
		[DispId(505)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x0600205F RID: 8287
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x06002060 RID: 8288
		[DispId(113)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x06002061 RID: 8289
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x06002062 RID: 8290
		[DispId(239)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearNotes();

		// Token: 0x06002063 RID: 8291
		[DispId(1037)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearOutline();

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06002064 RID: 8292
		[DispId(240)]
		int Column { [DispId(240)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002065 RID: 8293
		[DispId(510)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ColumnDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06002066 RID: 8294
		[DispId(241)]
		Range Columns { [TypeLibFunc(1024)] [DispId(241)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06002067 RID: 8295
		// (set) Token: 0x06002068 RID: 8296
		[DispId(242)]
		object ColumnWidth { [DispId(242)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(242)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002069 RID: 8297
		[DispId(482)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Consolidate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sources, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TopRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LeftColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateLinks);

		// Token: 0x0600206A RID: 8298
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x0600206B RID: 8299
		[DispId(1152)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int CopyFromRecordset([MarshalAs(UnmanagedType.IUnknown)] [In] object Data, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxColumns);

		// Token: 0x0600206C RID: 8300
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x0600206D RID: 8301
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600206E RID: 8302
		[DispId(457)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right);

		// Token: 0x0600206F RID: 8303
		[DispId(458)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06002070 RID: 8304
		[DispId(501)]
		Range CurrentArray { [DispId(501)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06002071 RID: 8305
		[DispId(243)]
		Range CurrentRegion { [DispId(243)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002072 RID: 8306
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x06002073 RID: 8307
		[DispId(464)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DataSeries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [In] XlDataSeriesType Type = XlDataSeriesType.xlDataSeriesLinear, [In] XlDataSeriesDate Date = XlDataSeriesDate.xlDay, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Step, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Stop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Trend);

		// Token: 0x17000FFC RID: 4092
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnIndex]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			[param: Optional]
			set;
		}

		// Token: 0x06002076 RID: 8310
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift);

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06002077 RID: 8311
		[DispId(543)]
		Range Dependents { [DispId(543)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002078 RID: 8312
		[DispId(245)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DialogBox();

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06002079 RID: 8313
		[DispId(545)]
		Range DirectDependents { [DispId(545)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x0600207A RID: 8314
		[DispId(546)]
		Range DirectPrecedents { [DispId(546)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600207B RID: 8315
		[DispId(1131)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object EditionOptions([In] XlEditionType Type, [In] XlEditionOptionsOption Option, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reference, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance ChartSize = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x0600207C RID: 8316
		[DispId(500)]
		Range End { [DispId(500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x0600207D RID: 8317
		[DispId(246)]
		Range EntireColumn { [TypeLibFunc(1024)] [DispId(246)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x0600207E RID: 8318
		[DispId(247)]
		Range EntireRow { [DispId(247)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600207F RID: 8319
		[DispId(248)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillDown();

		// Token: 0x06002080 RID: 8320
		[DispId(249)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillLeft();

		// Token: 0x06002081 RID: 8321
		[DispId(250)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillRight();

		// Token: 0x06002082 RID: 8322
		[DispId(251)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillUp();

		// Token: 0x06002083 RID: 8323
		[DispId(398)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Find([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookIn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [In] XlSearchDirection SearchDirection = XlSearchDirection.xlNext, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat);

		// Token: 0x06002084 RID: 8324
		[DispId(399)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindNext([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06002085 RID: 8325
		[DispId(400)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindPrevious([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06002086 RID: 8326
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06002087 RID: 8327
		// (set) Token: 0x06002088 RID: 8328
		[DispId(261)]
		object Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06002089 RID: 8329
		// (set) Token: 0x0600208A RID: 8330
		[DispId(586)]
		object FormulaArray { [DispId(586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x0600208B RID: 8331
		// (set) Token: 0x0600208C RID: 8332
		[DispId(1380)]
		XlFormulaLabel FormulaLabel { [DispId(1380)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1380)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x0600208D RID: 8333
		// (set) Token: 0x0600208E RID: 8334
		[DispId(262)]
		object FormulaHidden { [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x0600208F RID: 8335
		// (set) Token: 0x06002090 RID: 8336
		[DispId(263)]
		object FormulaLocal { [DispId(263)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(263)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06002091 RID: 8337
		// (set) Token: 0x06002092 RID: 8338
		[DispId(264)]
		object FormulaR1C1 { [DispId(264)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(264)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06002093 RID: 8339
		// (set) Token: 0x06002094 RID: 8340
		[DispId(265)]
		object FormulaR1C1Local { [DispId(265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002095 RID: 8341
		[DispId(571)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FunctionWizard();

		// Token: 0x06002096 RID: 8342
		[DispId(472)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool GoalSeek([MarshalAs(UnmanagedType.Struct)] [In] object Goal, [MarshalAs(UnmanagedType.Interface)] [In] Range ChangingCell);

		// Token: 0x06002097 RID: 8343
		[DispId(46)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Group([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object End, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object By, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Periods);

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06002098 RID: 8344
		[DispId(266)]
		object HasArray { [DispId(266)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06002099 RID: 8345
		[DispId(267)]
		object HasFormula { [DispId(267)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x0600209A RID: 8346
		[DispId(123)]
		object Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x0600209B RID: 8347
		// (set) Token: 0x0600209C RID: 8348
		[DispId(268)]
		object Hidden { [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x0600209D RID: 8349
		// (set) Token: 0x0600209E RID: 8350
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x0600209F RID: 8351
		// (set) Token: 0x060020A0 RID: 8352
		[DispId(201)]
		object IndentLevel { [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060020A1 RID: 8353
		[DispId(1381)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void InsertIndent([In] int InsertAmount);

		// Token: 0x060020A2 RID: 8354
		[DispId(252)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyOrigin);

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x060020A3 RID: 8355
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x060020A4 RID: 8356
		// (set) Token: 0x060020A5 RID: 8357
		[DispId(170)]
		object Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x060020A6 RID: 8358
		[DispId(495)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Justify();

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x060020A7 RID: 8359
		[DispId(127)]
		object Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x060020A8 RID: 8360
		[DispId(1187)]
		int ListHeaderRows { [DispId(1187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020A9 RID: 8361
		[DispId(253)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ListNames();

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x060020AA RID: 8362
		[DispId(691)]
		XlLocationInTable LocationInTable { [DispId(691)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x060020AB RID: 8363
		// (set) Token: 0x060020AC RID: 8364
		[DispId(269)]
		object Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060020AD RID: 8365
		[DispId(564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Across);

		// Token: 0x060020AE RID: 8366
		[DispId(1384)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UnMerge();

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x060020AF RID: 8367
		[DispId(1385)]
		Range MergeArea { [DispId(1385)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x060020B0 RID: 8368
		// (set) Token: 0x060020B1 RID: 8369
		[DispId(208)]
		object MergeCells { [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x060020B2 RID: 8370
		// (set) Token: 0x060020B3 RID: 8371
		[DispId(110)]
		object Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060020B4 RID: 8372
		[DispId(1032)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object NavigateArrow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TowardPrecedent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ArrowNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkNumber);

		// Token: 0x060020B5 RID: 8373
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x060020B6 RID: 8374
		[DispId(502)]
		Range Next { [DispId(502)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060020B7 RID: 8375
		[DispId(1127)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string NoteText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x060020B8 RID: 8376
		// (set) Token: 0x060020B9 RID: 8377
		[DispId(193)]
		object NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x060020BA RID: 8378
		// (set) Token: 0x060020BB RID: 8379
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x060020BC RID: 8380
		[DispId(254)]
		Range Offset { [DispId(254)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x060020BD RID: 8381
		// (set) Token: 0x060020BE RID: 8382
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x060020BF RID: 8383
		// (set) Token: 0x060020C0 RID: 8384
		[DispId(271)]
		object OutlineLevel { [DispId(271)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(271)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x060020C1 RID: 8385
		// (set) Token: 0x060020C2 RID: 8386
		[DispId(255)]
		int PageBreak { [DispId(255)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(255)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060020C3 RID: 8387
		[DispId(477)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Parse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ParseLine, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x060020C4 RID: 8388
		[DispId(1027)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x060020C5 RID: 8389
		[DispId(731)]
		PivotField PivotField { [DispId(731)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x060020C6 RID: 8390
		[DispId(740)]
		PivotItem PivotItem { [DispId(740)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x060020C7 RID: 8391
		[DispId(716)]
		PivotTable PivotTable { [DispId(716)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x060020C8 RID: 8392
		[DispId(544)]
		Range Precedents { [DispId(544)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x060020C9 RID: 8393
		[DispId(504)]
		object PrefixCharacter { [DispId(504)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x060020CA RID: 8394
		[DispId(503)]
		Range Previous { [DispId(503)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060020CB RID: 8395
		[TypeLibFunc(1024)]
		[DispId(905)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x060020CC RID: 8396
		[DispId(281)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060020CD RID: 8397
		[DispId(1386)]
		QueryTable QueryTable { [DispId(1386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060020CE RID: 8398
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060020CF RID: 8399
		[DispId(883)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveSubtotal();

		// Token: 0x060020D0 RID: 8400
		[DispId(226)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Replace([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] object Replacement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReplaceFormat);

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x060020D1 RID: 8401
		[DispId(256)]
		Range Resize { [DispId(256)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x060020D2 RID: 8402
		[DispId(257)]
		int Row { [DispId(257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020D3 RID: 8403
		[DispId(511)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range RowDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x060020D4 RID: 8404
		// (set) Token: 0x060020D5 RID: 8405
		[DispId(272)]
		object RowHeight { [DispId(272)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(272)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060020D6 RID: 8406
		[DispId(258)]
		Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060020D7 RID: 8407
		[DispId(259)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x060020D8 RID: 8408
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x060020D9 RID: 8409
		[DispId(496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Show();

		// Token: 0x060020DA RID: 8410
		[DispId(877)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowDependents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060020DB RID: 8411
		// (set) Token: 0x060020DC RID: 8412
		[DispId(585)]
		object ShowDetail { [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060020DD RID: 8413
		[DispId(878)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowErrors();

		// Token: 0x060020DE RID: 8414
		[DispId(879)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPrecedents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060020DF RID: 8415
		// (set) Token: 0x060020E0 RID: 8416
		[DispId(209)]
		object ShrinkToFit { [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060020E1 RID: 8417
		[DispId(880)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x060020E2 RID: 8418
		[DispId(881)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SortSpecial([In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x060020E3 RID: 8419
		[DispId(916)]
		SoundNote SoundNote { [DispId(916)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060020E4 RID: 8420
		[DispId(410)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range SpecialCells([In] XlCellType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value);

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x060020E5 RID: 8421
		// (set) Token: 0x060020E6 RID: 8422
		[DispId(260)]
		object Style { [DispId(260)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(260)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060020E7 RID: 8423
		[DispId(481)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SubscribeTo([MarshalAs(UnmanagedType.BStr)] [In] string Edition, [In] XlSubscribeToFormat Format = XlSubscribeToFormat.xlSubscribeToText);

		// Token: 0x060020E8 RID: 8424
		[DispId(882)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Subtotal([In] int GroupBy, [In] XlConsolidationFunction Function, [MarshalAs(UnmanagedType.Struct)] [In] object TotalList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageBreaks, [In] XlSummaryRow SummaryBelowData = XlSummaryRow.xlSummaryBelow);

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x060020E9 RID: 8425
		[DispId(273)]
		object Summary { [DispId(273)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060020EA RID: 8426
		[DispId(497)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Table([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowInput, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnInput);

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x060020EB RID: 8427
		[DispId(138)]
		object Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060020EC RID: 8428
		[DispId(1040)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object TextToColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [In] XlTextParsingType DataType = XlTextParsingType.xlDelimited, [In] XlTextQualifier TextQualifier = XlTextQualifier.xlTextQualifierDoubleQuote, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConsecutiveDelimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tab, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Semicolon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comma, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Space, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Other, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OtherChar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FieldInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DecimalSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ThousandsSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TrailingMinusNumbers);

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x060020ED RID: 8429
		[DispId(126)]
		object Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060020EE RID: 8430
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Ungroup();

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x060020EF RID: 8431
		// (set) Token: 0x060020F0 RID: 8432
		[DispId(274)]
		object UseStandardHeight { [DispId(274)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(274)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x060020F1 RID: 8433
		// (set) Token: 0x060020F2 RID: 8434
		[DispId(275)]
		object UseStandardWidth { [DispId(275)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(275)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x060020F3 RID: 8435
		[DispId(1387)]
		Validation Validation { [DispId(1387)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x060020F4 RID: 8436
		// (set) Token: 0x060020F5 RID: 8437
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x060020F6 RID: 8438
		// (set) Token: 0x060020F7 RID: 8439
		[DispId(1388)]
		object Value2 { [DispId(1388)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1388)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x060020F8 RID: 8440
		// (set) Token: 0x060020F9 RID: 8441
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x060020FA RID: 8442
		[DispId(122)]
		object Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x060020FB RID: 8443
		[DispId(348)]
		Worksheet Worksheet { [DispId(348)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x060020FC RID: 8444
		// (set) Token: 0x060020FD RID: 8445
		[DispId(276)]
		object WrapText { [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060020FE RID: 8446
		[DispId(1389)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment AddComment([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text);

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x060020FF RID: 8447
		[DispId(910)]
		Comment Comment { [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002100 RID: 8448
		[DispId(1390)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearComments();

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06002101 RID: 8449
		[DispId(1391)]
		Phonetic Phonetic { [DispId(1391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06002102 RID: 8450
		[DispId(1392)]
		FormatConditions FormatConditions { [DispId(1392)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06002103 RID: 8451
		// (set) Token: 0x06002104 RID: 8452
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06002105 RID: 8453
		[DispId(1393)]
		Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06002106 RID: 8454
		[DispId(1811)]
		Phonetics Phonetics { [DispId(1811)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002107 RID: 8455
		[DispId(1812)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetPhonetic();

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06002108 RID: 8456
		// (set) Token: 0x06002109 RID: 8457
		[DispId(1813)]
		string ID { [DispId(1813)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1813)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600210A RID: 8458
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x0600210B RID: 8459
		[DispId(2013)]
		PivotCell PivotCell { [DispId(2013)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600210C RID: 8460
		[DispId(2014)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Dirty();

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x0600210D RID: 8461
		[DispId(2015)]
		Errors Errors { [DispId(2015)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x0600210E RID: 8462
		[DispId(2016)]
		SmartTags SmartTags { [DispId(2016)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600210F RID: 8463
		[DispId(2017)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakFormulas);

		// Token: 0x06002110 RID: 8464
		[DispId(1928)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06002111 RID: 8465
		[DispId(2020)]
		bool AllowEdit { [DispId(2020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06002112 RID: 8466
		[DispId(2257)]
		ListObject ListObject { [DispId(2257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06002113 RID: 8467
		[DispId(2258)]
		XPath XPath { [DispId(2258)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
