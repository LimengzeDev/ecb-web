using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001EA RID: 490
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00020872-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface PivotTable
	{
		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06002357 RID: 9047
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06002358 RID: 9048
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06002359 RID: 9049
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600235A RID: 9050
		[DispId(708)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToTable);

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x0600235B RID: 9051
		[DispId(713)]
		object ColumnFields { [DispId(713)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x0600235C RID: 9052
		// (set) Token: 0x0600235D RID: 9053
		[DispId(694)]
		bool ColumnGrand { [DispId(694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x0600235E RID: 9054
		[DispId(702)]
		Range ColumnRange { [DispId(702)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600235F RID: 9055
		[DispId(706)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPages([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageField);

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06002360 RID: 9056
		[DispId(705)]
		Range DataBodyRange { [DispId(705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06002361 RID: 9057
		[DispId(715)]
		object DataFields { [DispId(715)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06002362 RID: 9058
		[DispId(704)]
		Range DataLabelRange { [DispId(704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06002363 RID: 9059
		// (set) Token: 0x06002364 RID: 9060
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06002365 RID: 9061
		// (set) Token: 0x06002366 RID: 9062
		[DispId(695)]
		bool HasAutoFormat { [DispId(695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06002367 RID: 9063
		[DispId(711)]
		object HiddenFields { [DispId(711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06002368 RID: 9064
		// (set) Token: 0x06002369 RID: 9065
		[DispId(698)]
		string InnerDetail { [DispId(698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x0600236A RID: 9066
		// (set) Token: 0x0600236B RID: 9067
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600236C RID: 9068
		[DispId(714)]
		object PageFields { [DispId(714)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x0600236D RID: 9069
		[DispId(703)]
		Range PageRange { [DispId(703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x0600236E RID: 9070
		[DispId(1482)]
		Range PageRangeCells { [DispId(1482)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600236F RID: 9071
		[DispId(718)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PivotFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06002370 RID: 9072
		[DispId(696)]
		DateTime RefreshDate { [DispId(696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06002371 RID: 9073
		[DispId(697)]
		string RefreshName { [DispId(697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002372 RID: 9074
		[DispId(717)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool RefreshTable();

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06002373 RID: 9075
		[DispId(712)]
		object RowFields { [DispId(712)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06002374 RID: 9076
		// (set) Token: 0x06002375 RID: 9077
		[DispId(693)]
		bool RowGrand { [DispId(693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06002376 RID: 9078
		[DispId(701)]
		Range RowRange { [DispId(701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06002377 RID: 9079
		// (set) Token: 0x06002378 RID: 9080
		[DispId(692)]
		bool SaveData { [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06002379 RID: 9081
		// (set) Token: 0x0600237A RID: 9082
		[DispId(686)]
		object SourceData { [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x0600237B RID: 9083
		[DispId(699)]
		Range TableRange1 { [DispId(699)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x0600237C RID: 9084
		[DispId(700)]
		Range TableRange2 { [DispId(700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x0600237D RID: 9085
		// (set) Token: 0x0600237E RID: 9086
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x0600237F RID: 9087
		[DispId(710)]
		object VisibleFields { [DispId(710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06002380 RID: 9088
		// (set) Token: 0x06002381 RID: 9089
		[DispId(1483)]
		int CacheIndex { [DispId(1483)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1483)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002382 RID: 9090
		[DispId(1484)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedFields CalculatedFields();

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06002383 RID: 9091
		// (set) Token: 0x06002384 RID: 9092
		[DispId(1485)]
		bool DisplayErrorString { [DispId(1485)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1485)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06002385 RID: 9093
		// (set) Token: 0x06002386 RID: 9094
		[DispId(1486)]
		bool DisplayNullString { [DispId(1486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06002387 RID: 9095
		// (set) Token: 0x06002388 RID: 9096
		[DispId(1487)]
		bool EnableDrilldown { [DispId(1487)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1487)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06002389 RID: 9097
		// (set) Token: 0x0600238A RID: 9098
		[DispId(1488)]
		bool EnableFieldDialog { [DispId(1488)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1488)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x0600238B RID: 9099
		// (set) Token: 0x0600238C RID: 9100
		[DispId(1489)]
		bool EnableWizard { [DispId(1489)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1489)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x0600238D RID: 9101
		// (set) Token: 0x0600238E RID: 9102
		[DispId(1490)]
		string ErrorString { [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600238F RID: 9103
		[DispId(1491)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		double GetData([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06002390 RID: 9104
		[DispId(1492)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ListFormulas();

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06002391 RID: 9105
		// (set) Token: 0x06002392 RID: 9106
		[DispId(1493)]
		bool ManualUpdate { [DispId(1493)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1493)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06002393 RID: 9107
		// (set) Token: 0x06002394 RID: 9108
		[DispId(1494)]
		bool MergeLabels { [DispId(1494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06002395 RID: 9109
		// (set) Token: 0x06002396 RID: 9110
		[DispId(1495)]
		string NullString { [DispId(1495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002397 RID: 9111
		[DispId(1496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache PivotCache();

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06002398 RID: 9112
		[DispId(1497)]
		PivotFormulas PivotFormulas { [DispId(1497)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002399 RID: 9113
		[DispId(684)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x0600239A RID: 9114
		// (set) Token: 0x0600239B RID: 9115
		[DispId(1498)]
		bool SubtotalHiddenPageItems { [DispId(1498)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1498)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x0600239C RID: 9116
		// (set) Token: 0x0600239D RID: 9117
		[DispId(1429)]
		int PageFieldOrder { [DispId(1429)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1429)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x0600239E RID: 9118
		// (set) Token: 0x0600239F RID: 9119
		[DispId(1499)]
		string PageFieldStyle { [DispId(1499)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1499)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x060023A0 RID: 9120
		// (set) Token: 0x060023A1 RID: 9121
		[DispId(1430)]
		int PageFieldWrapCount { [DispId(1430)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1430)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x060023A2 RID: 9122
		// (set) Token: 0x060023A3 RID: 9123
		[DispId(1500)]
		bool PreserveFormatting { [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023A4 RID: 9124
		[TypeLibFunc(1088)]
		[DispId(2087)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel);

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x060023A5 RID: 9125
		// (set) Token: 0x060023A6 RID: 9126
		[DispId(1502)]
		string PivotSelection { [DispId(1502)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1502)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x060023A7 RID: 9127
		// (set) Token: 0x060023A8 RID: 9128
		[DispId(1503)]
		XlPTSelectionMode SelectionMode { [DispId(1503)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1503)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x060023A9 RID: 9129
		// (set) Token: 0x060023AA RID: 9130
		[DispId(1504)]
		string TableStyle { [DispId(1504)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1504)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x060023AB RID: 9131
		// (set) Token: 0x060023AC RID: 9132
		[DispId(1505)]
		string Tag { [DispId(1505)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1505)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060023AD RID: 9133
		[DispId(680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x060023AE RID: 9134
		// (set) Token: 0x060023AF RID: 9135
		[DispId(1506)]
		string VacatedStyle { [DispId(1506)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1506)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060023B0 RID: 9136
		[DispId(116)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Format([In] XlPivotFormatType Format);

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x060023B1 RID: 9137
		// (set) Token: 0x060023B2 RID: 9138
		[DispId(1838)]
		bool PrintTitles { [DispId(1838)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1838)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x060023B3 RID: 9139
		[DispId(1839)]
		CubeFields CubeFields { [DispId(1839)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x060023B4 RID: 9140
		// (set) Token: 0x060023B5 RID: 9141
		[DispId(1840)]
		string GrandTotalName { [DispId(1840)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1840)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x060023B6 RID: 9142
		// (set) Token: 0x060023B7 RID: 9143
		[DispId(1841)]
		bool SmallGrid { [DispId(1841)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1841)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x060023B8 RID: 9144
		// (set) Token: 0x060023B9 RID: 9145
		[DispId(1842)]
		bool RepeatItemsOnEachPrintedPage { [DispId(1842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x060023BA RID: 9146
		// (set) Token: 0x060023BB RID: 9147
		[DispId(1843)]
		bool TotalsAnnotation { [DispId(1843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023BC RID: 9148
		[DispId(1501)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseStandardName);

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x060023BD RID: 9149
		// (set) Token: 0x060023BE RID: 9150
		[DispId(2089)]
		string PivotSelectionStandard { [DispId(2089)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2089)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060023BF RID: 9151
		[DispId(2090)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GetPivotData([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item14);

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x060023C0 RID: 9152
		[DispId(2120)]
		PivotField DataPivotField { [DispId(2120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x060023C1 RID: 9153
		// (set) Token: 0x060023C2 RID: 9154
		[DispId(2121)]
		bool EnableDataValueEditing { [DispId(2121)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2121)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023C3 RID: 9155
		[DispId(2122)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotField AddDataField([MarshalAs(UnmanagedType.IDispatch)] [In] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function);

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x060023C4 RID: 9156
		[DispId(2123)]
		string MDX { [DispId(2123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x060023C5 RID: 9157
		// (set) Token: 0x060023C6 RID: 9158
		[DispId(2124)]
		bool ViewCalculatedMembers { [DispId(2124)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2124)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x060023C7 RID: 9159
		[DispId(2125)]
		CalculatedMembers CalculatedMembers { [DispId(2125)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x060023C8 RID: 9160
		// (set) Token: 0x060023C9 RID: 9161
		[DispId(2126)]
		bool DisplayImmediateItems { [DispId(2126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023CA RID: 9162
		[DispId(2127)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy15([MarshalAs(UnmanagedType.Struct)] [In] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x060023CB RID: 9163
		// (set) Token: 0x060023CC RID: 9164
		[DispId(2128)]
		bool EnableFieldList { [DispId(2128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x060023CD RID: 9165
		// (set) Token: 0x060023CE RID: 9166
		[DispId(2129)]
		bool VisualTotals { [DispId(2129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x060023CF RID: 9167
		// (set) Token: 0x060023D0 RID: 9168
		[DispId(2130)]
		bool ShowPageMultipleItemLabel { [DispId(2130)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2130)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060023D1 RID: 9169
		[DispId(392)]
		XlPivotTableVersionList Version { [DispId(392)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060023D2 RID: 9170
		[DispId(2131)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CreateCubeFile([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Measures, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Levels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Members, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Properties);

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060023D3 RID: 9171
		// (set) Token: 0x060023D4 RID: 9172
		[DispId(2136)]
		bool DisplayEmptyRow { [DispId(2136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060023D5 RID: 9173
		// (set) Token: 0x060023D6 RID: 9174
		[DispId(2137)]
		bool DisplayEmptyColumn { [DispId(2137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060023D7 RID: 9175
		// (set) Token: 0x060023D8 RID: 9176
		[DispId(2138)]
		bool ShowCellBackgroundFromOLAP { [DispId(2138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
