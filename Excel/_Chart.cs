using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020000DD RID: 221
	[Guid("000208D6-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Chart
	{
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060004BB RID: 1211
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060004BC RID: 1212
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060004BD RID: 1213
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060004BE RID: 1214
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060004BF RID: 1215
		[LCIDConversion(2)]
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x060004C0 RID: 1216
		[DispId(117)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060004C1 RID: 1217
		[DispId(1373)]
		string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060004C2 RID: 1218
		// (set) Token: 0x060004C3 RID: 1219
		[DispId(-2147418112)]
		string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060004C4 RID: 1220
		[DispId(486)]
		int Index { [LCIDConversion(0)] [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004C5 RID: 1221
		[DispId(637)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060004C6 RID: 1222
		// (set) Token: 0x060004C7 RID: 1223
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060004C8 RID: 1224
		[DispId(502)]
		object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060004C9 RID: 1225
		// (set) Token: 0x060004CA RID: 1226
		[DispId(628)]
		string OnDoubleClick { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(628)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(628)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060004CB RID: 1227
		// (set) Token: 0x060004CC RID: 1228
		[DispId(1031)]
		string OnSheetActivate { [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060004CD RID: 1229
		// (set) Token: 0x060004CE RID: 1230
		[DispId(1081)]
		string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060004CF RID: 1231
		[DispId(998)]
		PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060004D0 RID: 1232
		[DispId(503)]
		object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060004D1 RID: 1233
		[LCIDConversion(7)]
		[TypeLibFunc(1088)]
		[DispId(905)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x060004D2 RID: 1234
		[LCIDConversion(1)]
		[DispId(281)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x060004D3 RID: 1235
		[DispId(282)]
		[LCIDConversion(5)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060004D4 RID: 1236
		[DispId(292)]
		bool ProtectContents { [LCIDConversion(0)] [DispId(292)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060004D5 RID: 1237
		[DispId(293)]
		bool ProtectDrawingObjects { [DispId(293)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060004D6 RID: 1238
		[DispId(1159)]
		bool ProtectionMode { [LCIDConversion(0)] [DispId(1159)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004D7 RID: 1239
		[TypeLibFunc(1089)]
		[DispId(65559)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy23();

		// Token: 0x060004D8 RID: 1240
		[LCIDConversion(9)]
		[DispId(284)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x060004D9 RID: 1241
		[DispId(235)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060004DA RID: 1242
		[LCIDConversion(1)]
		[DispId(285)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060004DB RID: 1243
		// (set) Token: 0x060004DC RID: 1244
		[DispId(558)]
		XlSheetVisibility Visible { [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060004DD RID: 1245
		[DispId(1377)]
		Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004DE RID: 1246
		[DispId(151)]
		[LCIDConversion(4)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x060004DF RID: 1247
		[DispId(760)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060004E0 RID: 1248
		[DispId(17)]
		ChartGroup Area3DGroup { [LCIDConversion(0)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004E1 RID: 1249
		[DispId(9)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AreaGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004E2 RID: 1250
		[TypeLibFunc(64)]
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat([In] int Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060004E3 RID: 1251
		// (set) Token: 0x060004E4 RID: 1252
		[DispId(107)]
		bool AutoScaling { [LCIDConversion(0)] [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004E5 RID: 1253
		[DispId(23)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Axes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x060004E6 RID: 1254
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060004E7 RID: 1255
		[DispId(18)]
		ChartGroup Bar3DGroup { [DispId(18)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004E8 RID: 1256
		[DispId(10)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object BarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004E9 RID: 1257
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(557)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060004EA RID: 1258
		[DispId(80)]
		ChartArea ChartArea { [LCIDConversion(0)] [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004EB RID: 1259
		[LCIDConversion(1)]
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004EC RID: 1260
		[DispId(1060)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060004ED RID: 1261
		[DispId(81)]
		ChartTitle ChartTitle { [LCIDConversion(0)] [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004EE RID: 1262
		[DispId(196)]
		[LCIDConversion(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChartWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLegend, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ValueTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraTitle);

		// Token: 0x060004EF RID: 1263
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004F0 RID: 1264
		[DispId(505)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060004F1 RID: 1265
		[DispId(19)]
		ChartGroup Column3DGroup { [LCIDConversion(0)] [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004F2 RID: 1266
		[DispId(11)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ColumnGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004F3 RID: 1267
		[DispId(213)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture, [In] XlPictureAppearance Size = XlPictureAppearance.xlPrinter);

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060004F4 RID: 1268
		[DispId(79)]
		Corners Corners { [DispId(79)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004F5 RID: 1269
		[DispId(458)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance Size = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060004F6 RID: 1270
		[DispId(1395)]
		DataTable DataTable { [DispId(1395)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060004F7 RID: 1271
		// (set) Token: 0x060004F8 RID: 1272
		[DispId(48)]
		int DepthPercent { [DispId(48)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004F9 RID: 1273
		[DispId(1120)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deselect();

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060004FA RID: 1274
		// (set) Token: 0x060004FB RID: 1275
		[DispId(93)]
		XlDisplayBlanksAs DisplayBlanksAs { [DispId(93)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004FC RID: 1276
		[DispId(14)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DoughnutGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004FD RID: 1277
		[TypeLibFunc(64)]
		[DispId(772)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004FE RID: 1278
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(88)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060004FF RID: 1279
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000500 RID: 1280
		// (set) Token: 0x06000501 RID: 1281
		[DispId(49)]
		int Elevation { [LCIDConversion(0)] [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000502 RID: 1282
		[DispId(1)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06000503 RID: 1283
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000504 RID: 1284
		[DispId(83)]
		Floor Floor { [LCIDConversion(0)] [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000505 RID: 1285
		// (set) Token: 0x06000506 RID: 1286
		[DispId(50)]
		int GapDepth { [DispId(50)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000507 RID: 1287
		[DispId(834)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000508 RID: 1288
		[DispId(1113)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000509 RID: 1289
		// (set) Token: 0x0600050A RID: 1290
		[DispId(52)]
		object HasAxis { [LCIDConversion(2)] [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(52)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600050B RID: 1291
		// (set) Token: 0x0600050C RID: 1292
		[DispId(1396)]
		bool HasDataTable { [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600050D RID: 1293
		// (set) Token: 0x0600050E RID: 1294
		[DispId(53)]
		bool HasLegend { [DispId(53)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600050F RID: 1295
		// (set) Token: 0x06000510 RID: 1296
		[DispId(54)]
		bool HasTitle { [LCIDConversion(0)] [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000511 RID: 1297
		// (set) Token: 0x06000512 RID: 1298
		[DispId(55)]
		int HeightPercent { [DispId(55)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000513 RID: 1299
		[DispId(1393)]
		Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000514 RID: 1300
		[DispId(841)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000515 RID: 1301
		[DispId(84)]
		Legend Legend { [LCIDConversion(0)] [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000516 RID: 1302
		[DispId(20)]
		ChartGroup Line3DGroup { [LCIDConversion(0)] [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000517 RID: 1303
		[DispId(12)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LineGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000518 RID: 1304
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(767)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000519 RID: 1305
		[DispId(832)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600051A RID: 1306
		[DispId(1397)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Chart Location([In] XlChartLocation Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x0600051B RID: 1307
		[LCIDConversion(1)]
		[DispId(799)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600051C RID: 1308
		[TypeLibFunc(64)]
		[DispId(826)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600051D RID: 1309
		[DispId(801)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600051E RID: 1310
		[LCIDConversion(1)]
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600051F RID: 1311
		// (set) Token: 0x06000520 RID: 1312
		[DispId(57)]
		int Perspective { [DispId(57)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000521 RID: 1313
		[DispId(771)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000522 RID: 1314
		[DispId(21)]
		ChartGroup Pie3DGroup { [DispId(21)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000523 RID: 1315
		[LCIDConversion(1)]
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PieGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000524 RID: 1316
		[DispId(85)]
		PlotArea PlotArea { [LCIDConversion(0)] [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000525 RID: 1317
		// (set) Token: 0x06000526 RID: 1318
		[DispId(92)]
		bool PlotVisibleOnly { [LCIDConversion(0)] [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000527 RID: 1319
		[LCIDConversion(1)]
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RadarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000528 RID: 1320
		[DispId(774)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000529 RID: 1321
		// (set) Token: 0x0600052A RID: 1322
		[DispId(58)]
		object RightAngleAxes { [LCIDConversion(0)] [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(58)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600052B RID: 1323
		// (set) Token: 0x0600052C RID: 1324
		[DispId(59)]
		object Rotation { [LCIDConversion(0)] [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(59)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600052D RID: 1325
		[LCIDConversion(1)]
		[DispId(830)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600052E RID: 1326
		[LCIDConversion(1)]
		[DispId(68)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600052F RID: 1327
		// (set) Token: 0x06000530 RID: 1328
		[DispId(94)]
		bool SizeWithWindow { [LCIDConversion(0)] [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(94)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000531 RID: 1329
		// (set) Token: 0x06000532 RID: 1330
		[DispId(1399)]
		bool ShowWindow { [DispId(1399)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1399)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000533 RID: 1331
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(838)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000534 RID: 1332
		// (set) Token: 0x06000535 RID: 1333
		[DispId(109)]
		int SubType { [DispId(109)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000536 RID: 1334
		[DispId(22)]
		ChartGroup SurfaceGroup { [DispId(22)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000537 RID: 1335
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(777)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000538 RID: 1336
		// (set) Token: 0x06000539 RID: 1337
		[DispId(108)]
		int Type { [TypeLibFunc(64)] [DispId(108)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600053A RID: 1338
		// (set) Token: 0x0600053B RID: 1339
		[DispId(1400)]
		XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600053C RID: 1340
		[DispId(1401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TypeName);

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600053D RID: 1341
		[DispId(86)]
		Walls Walls { [LCIDConversion(0)] [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600053E RID: 1342
		// (set) Token: 0x0600053F RID: 1343
		[DispId(210)]
		bool WallsAndGridlines2D { [DispId(210)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(210)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000540 RID: 1344
		[LCIDConversion(1)]
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object XYGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000541 RID: 1345
		// (set) Token: 0x06000542 RID: 1346
		[DispId(1403)]
		XlBarShape BarShape { [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000543 RID: 1347
		// (set) Token: 0x06000544 RID: 1348
		[DispId(202)]
		XlRowCol PlotBy { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000545 RID: 1349
		[DispId(1404)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyChartBuild();

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000546 RID: 1350
		// (set) Token: 0x06000547 RID: 1351
		[DispId(1405)]
		bool ProtectFormatting { [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000548 RID: 1352
		// (set) Token: 0x06000549 RID: 1353
		[DispId(1406)]
		bool ProtectData { [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600054A RID: 1354
		// (set) Token: 0x0600054B RID: 1355
		[DispId(1407)]
		bool ProtectGoalSeek { [DispId(1407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600054C RID: 1356
		// (set) Token: 0x0600054D RID: 1357
		[DispId(1408)]
		bool ProtectSelection { [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600054E RID: 1358
		[DispId(1409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetChartElement([In] int x, [In] int y, [In] ref int ElementID, [In] ref int Arg1, [In] ref int Arg2);

		// Token: 0x0600054F RID: 1359
		[DispId(1413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSourceData([MarshalAs(UnmanagedType.Interface)] [In] Range Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy);

		// Token: 0x06000550 RID: 1360
		[DispId(1414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Export([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Interactive);

		// Token: 0x06000551 RID: 1361
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000552 RID: 1362
		[DispId(1814)]
		PivotLayout PivotLayout { [DispId(1814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000553 RID: 1363
		// (set) Token: 0x06000554 RID: 1364
		[DispId(1815)]
		bool HasPivotFields { [DispId(1815)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1815)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000555 RID: 1365
		[DispId(1816)]
		Scripts Scripts { [DispId(1816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000556 RID: 1366
		[DispId(1772)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000557 RID: 1367
		[DispId(1041)]
		Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000558 RID: 1368
		[DispId(2021)]
		MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000559 RID: 1369
		[DispId(1922)]
		[LCIDConversion(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x0600055A RID: 1370
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x0600055B RID: 1371
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);
	}
}
