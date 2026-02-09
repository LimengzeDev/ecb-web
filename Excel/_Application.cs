using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Excel
{
	// Token: 0x020000D9 RID: 217
	[Guid("000208D5-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface _Application
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001AF RID: 431
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001B0 RID: 432
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001B1 RID: 433
		[DispId(150)]
		Application Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001B2 RID: 434
		[DispId(305)]
		Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001B3 RID: 435
		[DispId(183)]
		Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001B4 RID: 436
		[DispId(815)]
		DialogSheet ActiveDialog { [TypeLibFunc(64)] [DispId(815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001B5 RID: 437
		[DispId(758)]
		MenuBar ActiveMenuBar { [DispId(758)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001B6 RID: 438
		// (set) Token: 0x060001B7 RID: 439
		[DispId(306)]
		string ActivePrinter { [DispId(306)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(306)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001B8 RID: 440
		[DispId(307)]
		object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001B9 RID: 441
		[DispId(759)]
		Window ActiveWindow { [DispId(759)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001BA RID: 442
		[DispId(308)]
		Workbook ActiveWorkbook { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001BB RID: 443
		[DispId(549)]
		AddIns AddIns { [DispId(549)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001BC RID: 444
		[DispId(1438)]
		Assistant Assistant { [DispId(1438)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001BD RID: 445
		[LCIDConversion(0)]
		[DispId(279)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Calculate();

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001BE RID: 446
		[DispId(238)]
		Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001BF RID: 447
		[DispId(121)]
		Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001C0 RID: 448
		[DispId(241)]
		Range Columns { [TypeLibFunc(1024)] [DispId(241)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001C1 RID: 449
		[DispId(1439)]
		CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001C2 RID: 450
		[DispId(332)]
		int DDEAppReturnCode { [LCIDConversion(0)] [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060001C3 RID: 451
		[LCIDConversion(2)]
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060001C4 RID: 452
		[LCIDConversion(2)]
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x060001C5 RID: 453
		[LCIDConversion(3)]
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.Struct)] [In] object Item, [MarshalAs(UnmanagedType.Struct)] [In] object Data);

		// Token: 0x060001C6 RID: 454
		[LCIDConversion(2)]
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x060001C7 RID: 455
		[LCIDConversion(1)]
		[DispId(337)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDETerminate([In] int Channel);

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001C8 RID: 456
		[DispId(764)]
		Sheets DialogSheets { [TypeLibFunc(64)] [DispId(764)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001C9 RID: 457
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060001CA RID: 458
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060001CB RID: 459
		[LCIDConversion(1)]
		[DispId(350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ExecuteExcel4Macro([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060001CC RID: 460
		[DispId(766)]
		[LCIDConversion(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Intersect([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001CD RID: 461
		[DispId(589)]
		MenuBars MenuBars { [TypeLibFunc(64)] [DispId(589)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001CE RID: 462
		[DispId(582)]
		Modules Modules { [TypeLibFunc(64)] [DispId(582)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001CF RID: 463
		[DispId(442)]
		Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001D0 RID: 464
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001D1 RID: 465
		[DispId(258)]
		Range Rows { [TypeLibFunc(1024)] [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001D2 RID: 466
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x060001D3 RID: 467
		[TypeLibFunc(1024)]
		[LCIDConversion(31)]
		[DispId(806)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Run2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001D4 RID: 468
		[DispId(147)]
		object Selection { [DispId(147)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001D5 RID: 469
		[DispId(383)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendKeys([MarshalAs(UnmanagedType.Struct)] [In] object Keys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001D6 RID: 470
		[DispId(485)]
		Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001D7 RID: 471
		[DispId(776)]
		Menu ShortcutMenus { [TypeLibFunc(64)] [DispId(776)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001D8 RID: 472
		[DispId(778)]
		Workbook ThisWorkbook { [DispId(778)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001D9 RID: 473
		[DispId(552)]
		Toolbars Toolbars { [TypeLibFunc(64)] [DispId(552)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001DA RID: 474
		[LCIDConversion(30)]
		[DispId(779)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Union([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001DB RID: 475
		[DispId(430)]
		Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001DC RID: 476
		[DispId(572)]
		Workbooks Workbooks { [DispId(572)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001DD RID: 477
		[DispId(1440)]
		WorksheetFunction WorksheetFunction { [DispId(1440)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001DE RID: 478
		[DispId(494)]
		Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001DF RID: 479
		[DispId(581)]
		Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060001E0 RID: 480
		[DispId(579)]
		Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001E1 RID: 481
		[DispId(1095)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateMicrosoftApp([In] XlMSApplication Index);

		// Token: 0x060001E2 RID: 482
		[LCIDConversion(3)]
		[DispId(216)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddChartAutoFormat([MarshalAs(UnmanagedType.Struct)] [In] object Chart, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description);

		// Token: 0x060001E3 RID: 483
		[DispId(780)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddCustomList([MarshalAs(UnmanagedType.Struct)] [In] object ListArray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ByRow);

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060001E4 RID: 484
		// (set) Token: 0x060001E5 RID: 485
		[DispId(930)]
		bool AlertBeforeOverwriting { [DispId(930)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(930)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001E6 RID: 486
		// (set) Token: 0x060001E7 RID: 487
		[DispId(313)]
		string AltStartupPath { [DispId(313)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060001E8 RID: 488
		// (set) Token: 0x060001E9 RID: 489
		[DispId(992)]
		bool AskToUpdateLinks { [DispId(992)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(992)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001EA RID: 490
		// (set) Token: 0x060001EB RID: 491
		[DispId(1180)]
		bool EnableAnimations { [DispId(1180)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1180)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060001EC RID: 492
		[DispId(1145)]
		AutoCorrect AutoCorrect { [DispId(1145)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060001ED RID: 493
		[DispId(314)]
		int Build { [DispId(314)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060001EE RID: 494
		// (set) Token: 0x060001EF RID: 495
		[DispId(315)]
		bool CalculateBeforeSave { [LCIDConversion(0)] [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060001F0 RID: 496
		// (set) Token: 0x060001F1 RID: 497
		[DispId(316)]
		XlCalculation Calculation { [LCIDConversion(0)] [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060001F2 RID: 498
		[DispId(317)]
		object Caller { [LCIDConversion(1)] [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060001F3 RID: 499
		[DispId(318)]
		bool CanPlaySounds { [LCIDConversion(0)] [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060001F4 RID: 500
		[DispId(319)]
		bool CanRecordSounds { [DispId(319)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060001F5 RID: 501
		// (set) Token: 0x060001F6 RID: 502
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060001F7 RID: 503
		// (set) Token: 0x060001F8 RID: 504
		[DispId(320)]
		bool CellDragAndDrop { [LCIDConversion(0)] [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(320)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001F9 RID: 505
		[LCIDConversion(1)]
		[DispId(1086)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		double CentimetersToPoints([In] double Centimeters);

		// Token: 0x060001FA RID: 506
		[LCIDConversion(3)]
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase);

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060001FB RID: 507
		[DispId(321)]
		object ClipboardFormats { [DispId(321)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060001FC RID: 508
		// (set) Token: 0x060001FD RID: 509
		[DispId(322)]
		bool DisplayClipboardWindow { [DispId(322)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060001FE RID: 510
		// (set) Token: 0x060001FF RID: 511
		[DispId(365)]
		bool ColorButtons { [DispId(365)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(365)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000200 RID: 512
		// (set) Token: 0x06000201 RID: 513
		[DispId(323)]
		XlCommandUnderlines CommandUnderlines { [DispId(323)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000202 RID: 514
		// (set) Token: 0x06000203 RID: 515
		[DispId(324)]
		bool ConstrainNumeric { [LCIDConversion(0)] [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000204 RID: 516
		[LCIDConversion(5)]
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ConvertFormula([MarshalAs(UnmanagedType.Struct)] [In] object Formula, [In] XlReferenceStyle FromReferenceStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToReferenceStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToAbsolute, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RelativeTo);

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000205 RID: 517
		// (set) Token: 0x06000206 RID: 518
		[DispId(991)]
		bool CopyObjectsWithCells { [LCIDConversion(0)] [DispId(991)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(991)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000207 RID: 519
		// (set) Token: 0x06000208 RID: 520
		[DispId(1161)]
		XlMousePointer Cursor { [LCIDConversion(0)] [DispId(1161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000209 RID: 521
		[DispId(787)]
		int CustomListCount { [DispId(787)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600020A RID: 522
		// (set) Token: 0x0600020B RID: 523
		[DispId(330)]
		XlCutCopyMode CutCopyMode { [DispId(330)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600020C RID: 524
		// (set) Token: 0x0600020D RID: 525
		[DispId(331)]
		int DataEntryMode { [LCIDConversion(0)] [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600020E RID: 526
		[DispId(1782)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy1([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4);

		// Token: 0x0600020F RID: 527
		[TypeLibFunc(64)]
		[DispId(1783)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8);

		// Token: 0x06000210 RID: 528
		[TypeLibFunc(64)]
		[DispId(1784)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy3();

		// Token: 0x06000211 RID: 529
		[TypeLibFunc(64)]
		[DispId(1785)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy4([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15);

		// Token: 0x06000212 RID: 530
		[DispId(1786)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy5([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13);

		// Token: 0x06000213 RID: 531
		[TypeLibFunc(64)]
		[DispId(1787)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy6();

		// Token: 0x06000214 RID: 532
		[TypeLibFunc(64)]
		[DispId(1788)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy7();

		// Token: 0x06000215 RID: 533
		[TypeLibFunc(64)]
		[DispId(1789)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy8([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1);

		// Token: 0x06000216 RID: 534
		[DispId(1790)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy9();

		// Token: 0x06000217 RID: 535
		[TypeLibFunc(64)]
		[DispId(1791)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Dummy10([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object arg);

		// Token: 0x06000218 RID: 536
		[TypeLibFunc(64)]
		[DispId(1792)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy11();

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000219 RID: 537
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600021A RID: 538
		// (set) Token: 0x0600021B RID: 539
		[DispId(1038)]
		string DefaultFilePath { [DispId(1038)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1038)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600021C RID: 540
		[LCIDConversion(1)]
		[DispId(217)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteChartAutoFormat([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x0600021D RID: 541
		[LCIDConversion(1)]
		[DispId(783)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteCustomList([In] int ListNum);

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600021E RID: 542
		[DispId(761)]
		Dialogs Dialogs { [DispId(761)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600021F RID: 543
		// (set) Token: 0x06000220 RID: 544
		[DispId(343)]
		bool DisplayAlerts { [LCIDConversion(0)] [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000221 RID: 545
		// (set) Token: 0x06000222 RID: 546
		[DispId(344)]
		bool DisplayFormulaBar { [LCIDConversion(0)] [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000223 RID: 547
		// (set) Token: 0x06000224 RID: 548
		[DispId(1061)]
		bool DisplayFullScreen { [LCIDConversion(0)] [DispId(1061)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1061)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000225 RID: 549
		// (set) Token: 0x06000226 RID: 550
		[DispId(345)]
		bool DisplayNoteIndicator { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000227 RID: 551
		// (set) Token: 0x06000228 RID: 552
		[DispId(1196)]
		XlCommentDisplayMode DisplayCommentIndicator { [DispId(1196)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1196)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000229 RID: 553
		// (set) Token: 0x0600022A RID: 554
		[DispId(927)]
		bool DisplayExcel4Menus { [DispId(927)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(927)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600022B RID: 555
		// (set) Token: 0x0600022C RID: 556
		[DispId(926)]
		bool DisplayRecentFiles { [DispId(926)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(926)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600022D RID: 557
		// (set) Token: 0x0600022E RID: 558
		[DispId(346)]
		bool DisplayScrollBars { [LCIDConversion(0)] [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(346)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600022F RID: 559
		// (set) Token: 0x06000230 RID: 560
		[DispId(347)]
		bool DisplayStatusBar { [DispId(347)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000231 RID: 561
		[DispId(349)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoubleClick();

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000232 RID: 562
		// (set) Token: 0x06000233 RID: 563
		[DispId(929)]
		bool EditDirectlyInCell { [LCIDConversion(0)] [DispId(929)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(929)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000234 RID: 564
		// (set) Token: 0x06000235 RID: 565
		[DispId(1179)]
		bool EnableAutoComplete { [DispId(1179)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1179)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000236 RID: 566
		// (set) Token: 0x06000237 RID: 567
		[DispId(1096)]
		XlEnableCancelKey EnableCancelKey { [LCIDConversion(0)] [DispId(1096)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1096)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000238 RID: 568
		// (set) Token: 0x06000239 RID: 569
		[DispId(1197)]
		bool EnableSound { [DispId(1197)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1197)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600023A RID: 570
		// (set) Token: 0x0600023B RID: 571
		[DispId(1064)]
		bool EnableTipWizard { [LCIDConversion(0)] [DispId(1064)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1064)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600023C RID: 572
		[DispId(931)]
		object FileConverters { [DispId(931)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600023D RID: 573
		[DispId(1200)]
		FileSearch FileSearch { [DispId(1200)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600023E RID: 574
		[DispId(1201)]
		IFind FileFind { [DispId(1201)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600023F RID: 575
		[DispId(1068)]
		[TypeLibFunc(1088)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _FindFile();

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000240 RID: 576
		// (set) Token: 0x06000241 RID: 577
		[DispId(351)]
		bool FixedDecimal { [DispId(351)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(351)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000242 RID: 578
		// (set) Token: 0x06000243 RID: 579
		[DispId(352)]
		int FixedDecimalPlaces { [DispId(352)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(352)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000244 RID: 580
		[DispId(786)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetCustomListContents([In] int ListNum);

		// Token: 0x06000245 RID: 581
		[LCIDConversion(1)]
		[DispId(785)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetCustomListNum([MarshalAs(UnmanagedType.Struct)] [In] object ListArray);

		// Token: 0x06000246 RID: 582
		[LCIDConversion(5)]
		[DispId(1075)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetOpenFilename([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFilter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ButtonText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MultiSelect);

		// Token: 0x06000247 RID: 583
		[DispId(1076)]
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetSaveAsFilename([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object InitialFilename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFilter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ButtonText);

		// Token: 0x06000248 RID: 584
		[DispId(475)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Goto([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scroll);

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000249 RID: 585
		// (set) Token: 0x0600024A RID: 586
		[DispId(123)]
		double Height { [LCIDConversion(0)] [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600024B RID: 587
		[LCIDConversion(2)]
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID);

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600024C RID: 588
		// (set) Token: 0x0600024D RID: 589
		[DispId(356)]
		bool IgnoreRemoteRequests { [DispId(356)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600024E RID: 590
		[LCIDConversion(1)]
		[DispId(1087)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		double InchesToPoints([In] double Inches);

		// Token: 0x0600024F RID: 591
		[LCIDConversion(8)]
		[DispId(357)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object InputBox([MarshalAs(UnmanagedType.BStr)] [In] string Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000250 RID: 592
		// (set) Token: 0x06000251 RID: 593
		[DispId(361)]
		bool Interactive { [DispId(361)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(361)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000252 RID: 594
		[DispId(362)]
		object International { [LCIDConversion(1)] [DispId(362)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000253 RID: 595
		// (set) Token: 0x06000254 RID: 596
		[DispId(363)]
		bool Iteration { [DispId(363)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000255 RID: 597
		// (set) Token: 0x06000256 RID: 598
		[DispId(364)]
		bool LargeButtons { [DispId(364)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(364)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000257 RID: 599
		// (set) Token: 0x06000258 RID: 600
		[DispId(127)]
		double Left { [DispId(127)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000259 RID: 601
		[DispId(366)]
		string LibraryPath { [LCIDConversion(0)] [DispId(366)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600025A RID: 602
		[DispId(1135)]
		[LCIDConversion(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MacroOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasMenu, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StatusBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile);

		// Token: 0x0600025B RID: 603
		[DispId(945)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailLogoff();

		// Token: 0x0600025C RID: 604
		[LCIDConversion(3)]
		[DispId(943)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailLogon([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DownloadNewMail);

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600025D RID: 605
		[DispId(942)]
		object MailSession { [DispId(942)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600025E RID: 606
		[DispId(971)]
		XlMailSystem MailSystem { [LCIDConversion(0)] [DispId(971)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600025F RID: 607
		[DispId(367)]
		bool MathCoprocessorAvailable { [LCIDConversion(0)] [DispId(367)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000260 RID: 608
		// (set) Token: 0x06000261 RID: 609
		[DispId(368)]
		double MaxChange { [DispId(368)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(368)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000262 RID: 610
		// (set) Token: 0x06000263 RID: 611
		[DispId(369)]
		int MaxIterations { [DispId(369)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(369)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000264 RID: 612
		[DispId(370)]
		int MemoryFree { [DispId(370)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000265 RID: 613
		[DispId(371)]
		int MemoryTotal { [LCIDConversion(0)] [DispId(371)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000266 RID: 614
		[DispId(372)]
		int MemoryUsed { [TypeLibFunc(64)] [DispId(372)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000267 RID: 615
		[DispId(373)]
		bool MouseAvailable { [LCIDConversion(0)] [DispId(373)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000268 RID: 616
		// (set) Token: 0x06000269 RID: 617
		[DispId(374)]
		bool MoveAfterReturn { [DispId(374)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(374)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600026A RID: 618
		// (set) Token: 0x0600026B RID: 619
		[DispId(1144)]
		XlDirection MoveAfterReturnDirection { [LCIDConversion(0)] [DispId(1144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1144)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600026C RID: 620
		[DispId(1202)]
		RecentFiles RecentFiles { [DispId(1202)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600026D RID: 621
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600026E RID: 622
		[LCIDConversion(0)]
		[DispId(972)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook NextLetter();

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600026F RID: 623
		[DispId(388)]
		string NetworkTemplatesPath { [LCIDConversion(0)] [DispId(388)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000270 RID: 624
		[DispId(1203)]
		ODBCErrors ODBCErrors { [DispId(1203)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000271 RID: 625
		// (set) Token: 0x06000272 RID: 626
		[DispId(1204)]
		int ODBCTimeout { [DispId(1204)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000273 RID: 627
		// (set) Token: 0x06000274 RID: 628
		[DispId(625)]
		string OnCalculate { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(625)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(625)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000275 RID: 629
		// (set) Token: 0x06000276 RID: 630
		[DispId(629)]
		string OnData { [DispId(629)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(629)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000277 RID: 631
		// (set) Token: 0x06000278 RID: 632
		[DispId(628)]
		string OnDoubleClick { [LCIDConversion(0)] [DispId(628)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(628)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000279 RID: 633
		// (set) Token: 0x0600027A RID: 634
		[DispId(627)]
		string OnEntry { [LCIDConversion(0)] [DispId(627)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(627)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600027B RID: 635
		[DispId(626)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OnKey([MarshalAs(UnmanagedType.BStr)] [In] string Key, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Procedure);

		// Token: 0x0600027C RID: 636
		[LCIDConversion(2)]
		[DispId(769)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OnRepeat([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure);

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600027D RID: 637
		// (set) Token: 0x0600027E RID: 638
		[DispId(1031)]
		string OnSheetActivate { [TypeLibFunc(64)] [DispId(1031)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1031)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600027F RID: 639
		// (set) Token: 0x06000280 RID: 640
		[DispId(1081)]
		string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000281 RID: 641
		[DispId(624)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OnTime([MarshalAs(UnmanagedType.Struct)] [In] object EarliestTime, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LatestTime, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Schedule);

		// Token: 0x06000282 RID: 642
		[LCIDConversion(2)]
		[DispId(770)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OnUndo([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure);

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000283 RID: 643
		// (set) Token: 0x06000284 RID: 644
		[DispId(623)]
		string OnWindow { [LCIDConversion(0)] [DispId(623)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(623)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000285 RID: 645
		[DispId(375)]
		string OperatingSystem { [LCIDConversion(0)] [DispId(375)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000286 RID: 646
		[DispId(376)]
		string OrganizationName { [DispId(376)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000287 RID: 647
		[DispId(291)]
		string Path { [DispId(291)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000288 RID: 648
		[DispId(377)]
		string PathSeparator { [DispId(377)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000289 RID: 649
		[DispId(378)]
		object PreviousSelections { [LCIDConversion(1)] [DispId(378)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600028A RID: 650
		// (set) Token: 0x0600028B RID: 651
		[DispId(1205)]
		bool PivotTableSelection { [DispId(1205)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1205)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600028C RID: 652
		// (set) Token: 0x0600028D RID: 653
		[DispId(1062)]
		bool PromptForSummaryInfo { [DispId(1062)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1062)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600028E RID: 654
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x0600028F RID: 655
		[LCIDConversion(2)]
		[DispId(773)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecordMacro([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BasicCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object XlmCode);

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000290 RID: 656
		[DispId(379)]
		bool RecordRelative { [LCIDConversion(0)] [DispId(379)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000291 RID: 657
		// (set) Token: 0x06000292 RID: 658
		[DispId(380)]
		XlReferenceStyle ReferenceStyle { [DispId(380)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(380)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000293 RID: 659
		[DispId(775)]
		object RegisteredFunctions { [DispId(775)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000294 RID: 660
		[LCIDConversion(1)]
		[DispId(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool RegisterXLL([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06000295 RID: 661
		[DispId(301)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Repeat();

		// Token: 0x06000296 RID: 662
		[TypeLibFunc(64)]
		[DispId(928)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTipWizard();

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000297 RID: 663
		// (set) Token: 0x06000298 RID: 664
		[DispId(1206)]
		bool RollZoom { [DispId(1206)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1206)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000299 RID: 665
		[LCIDConversion(1)]
		[DispId(283)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x0600029A RID: 666
		[LCIDConversion(1)]
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveWorkspace([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600029B RID: 667
		// (set) Token: 0x0600029C RID: 668
		[DispId(382)]
		bool ScreenUpdating { [DispId(382)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(382)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600029D RID: 669
		[DispId(219)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDefaultChart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FormatName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery);

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600029E RID: 670
		// (set) Token: 0x0600029F RID: 671
		[DispId(993)]
		int SheetsInNewWorkbook { [LCIDConversion(0)] [DispId(993)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(993)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060002A0 RID: 672
		// (set) Token: 0x060002A1 RID: 673
		[DispId(1207)]
		bool ShowChartTipNames { [DispId(1207)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1207)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060002A2 RID: 674
		// (set) Token: 0x060002A3 RID: 675
		[DispId(1208)]
		bool ShowChartTipValues { [DispId(1208)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1208)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002A4 RID: 676
		// (set) Token: 0x060002A5 RID: 677
		[DispId(924)]
		string StandardFont { [DispId(924)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(924)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002A6 RID: 678
		// (set) Token: 0x060002A7 RID: 679
		[DispId(925)]
		double StandardFontSize { [DispId(925)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(925)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002A8 RID: 680
		[DispId(385)]
		string StartupPath { [LCIDConversion(0)] [DispId(385)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002A9 RID: 681
		// (set) Token: 0x060002AA RID: 682
		[DispId(386)]
		object StatusBar { [DispId(386)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [DispId(386)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002AB RID: 683
		[DispId(381)]
		string TemplatesPath { [LCIDConversion(0)] [DispId(381)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002AC RID: 684
		// (set) Token: 0x060002AD RID: 685
		[DispId(387)]
		bool ShowToolTips { [DispId(387)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(387)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002AE RID: 686
		// (set) Token: 0x060002AF RID: 687
		[DispId(126)]
		double Top { [LCIDConversion(0)] [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002B0 RID: 688
		// (set) Token: 0x060002B1 RID: 689
		[DispId(1209)]
		XlFileFormat DefaultSaveFormat { [DispId(1209)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1209)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002B2 RID: 690
		// (set) Token: 0x060002B3 RID: 691
		[DispId(310)]
		string TransitionMenuKey { [LCIDConversion(0)] [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002B4 RID: 692
		// (set) Token: 0x060002B5 RID: 693
		[DispId(311)]
		int TransitionMenuKeyAction { [DispId(311)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002B6 RID: 694
		// (set) Token: 0x060002B7 RID: 695
		[DispId(312)]
		bool TransitionNavigKeys { [DispId(312)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(312)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060002B8 RID: 696
		[LCIDConversion(0)]
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Undo();

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002B9 RID: 697
		[DispId(389)]
		double UsableHeight { [LCIDConversion(0)] [DispId(389)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002BA RID: 698
		[DispId(390)]
		double UsableWidth { [LCIDConversion(0)] [DispId(390)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002BB RID: 699
		// (set) Token: 0x060002BC RID: 700
		[DispId(1210)]
		bool UserControl { [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002BD RID: 701
		// (set) Token: 0x060002BE RID: 702
		[DispId(391)]
		string UserName { [DispId(391)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(391)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002BF RID: 703
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002C0 RID: 704
		[DispId(1211)]
		VBE VBE { [DispId(1211)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002C1 RID: 705
		[DispId(392)]
		string Version { [LCIDConversion(0)] [DispId(392)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002C2 RID: 706
		// (set) Token: 0x060002C3 RID: 707
		[DispId(558)]
		bool Visible { [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060002C4 RID: 708
		[LCIDConversion(1)]
		[DispId(788)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Volatile([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Volatile);

		// Token: 0x060002C5 RID: 709
		[LCIDConversion(1)]
		[TypeLibFunc(1088)]
		[DispId(393)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Wait([MarshalAs(UnmanagedType.Struct)] [In] object Time);

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002C6 RID: 710
		// (set) Token: 0x060002C7 RID: 711
		[DispId(122)]
		double Width { [LCIDConversion(0)] [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002C8 RID: 712
		[DispId(395)]
		bool WindowsForPens { [LCIDConversion(0)] [DispId(395)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002C9 RID: 713
		// (set) Token: 0x060002CA RID: 714
		[DispId(396)]
		XlWindowState WindowState { [LCIDConversion(0)] [DispId(396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002CB RID: 715
		// (set) Token: 0x060002CC RID: 716
		[DispId(2)]
		int UILanguage { [LCIDConversion(0)] [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002CD RID: 717
		// (set) Token: 0x060002CE RID: 718
		[DispId(229)]
		int DefaultSheetDirection { [LCIDConversion(0)] [DispId(229)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(229)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002CF RID: 719
		// (set) Token: 0x060002D0 RID: 720
		[DispId(232)]
		int CursorMovement { [LCIDConversion(0)] [DispId(232)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(232)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060002D1 RID: 721
		// (set) Token: 0x060002D2 RID: 722
		[DispId(233)]
		bool ControlCharacters { [DispId(233)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(233)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060002D3 RID: 723
		[TypeLibFunc(1088)]
		[DispId(169)]
		[LCIDConversion(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _WSFunction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060002D4 RID: 724
		// (set) Token: 0x060002D5 RID: 725
		[DispId(1212)]
		bool EnableEvents { [DispId(1212)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1212)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060002D6 RID: 726
		// (set) Token: 0x060002D7 RID: 727
		[DispId(1213)]
		bool DisplayInfoWindow { [DispId(1213)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1213)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060002D8 RID: 728
		[DispId(1770)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Wait([MarshalAs(UnmanagedType.Struct)] [In] object Time);

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060002D9 RID: 729
		// (set) Token: 0x060002DA RID: 730
		[DispId(1793)]
		bool ExtendList { [DispId(1793)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1793)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060002DB RID: 731
		[DispId(1794)]
		OLEDBErrors OLEDBErrors { [DispId(1794)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060002DC RID: 732
		[DispId(1795)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPhonetic([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text);

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060002DD RID: 733
		[DispId(1796)]
		COMAddIns COMAddIns { [DispId(1796)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060002DE RID: 734
		[DispId(1797)]
		DefaultWebOptions DefaultWebOptions { [DispId(1797)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060002DF RID: 735
		[DispId(1798)]
		string ProductCode { [DispId(1798)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060002E0 RID: 736
		[DispId(1799)]
		string UserLibraryPath { [DispId(1799)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060002E1 RID: 737
		// (set) Token: 0x060002E2 RID: 738
		[DispId(1800)]
		bool AutoPercentEntry { [DispId(1800)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1800)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060002E3 RID: 739
		[DispId(1801)]
		LanguageSettings LanguageSettings { [DispId(1801)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060002E4 RID: 740
		[DispId(1802)]
		object Dummy101 { [DispId(1802)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002E5 RID: 741
		[DispId(1803)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy12([MarshalAs(UnmanagedType.Interface)] [In] PivotTable p1, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable p2);

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060002E6 RID: 742
		[DispId(1804)]
		AnswerWizard AnswerWizard { [DispId(1804)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060002E7 RID: 743
		[DispId(1805)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CalculateFull();

		// Token: 0x060002E8 RID: 744
		[LCIDConversion(0)]
		[DispId(1771)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool FindFile();

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060002E9 RID: 745
		[DispId(1806)]
		int CalculationVersion { [DispId(1806)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060002EA RID: 746
		// (set) Token: 0x060002EB RID: 747
		[DispId(1807)]
		bool ShowWindowsInTaskbar { [DispId(1807)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1807)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060002EC RID: 748
		// (set) Token: 0x060002ED RID: 749
		[DispId(1808)]
		MsoFeatureInstall FeatureInstall { [DispId(1808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060002EE RID: 750
		[DispId(1932)]
		bool Ready { [DispId(1932)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002EF RID: 751
		[DispId(1933)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy13([MarshalAs(UnmanagedType.Struct)] [In] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060002F0 RID: 752
		// (set) Token: 0x060002F1 RID: 753
		[DispId(1934)]
		CellFormat FindFormat { [DispId(1934)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1934)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060002F2 RID: 754
		// (set) Token: 0x060002F3 RID: 755
		[DispId(1935)]
		CellFormat ReplaceFormat { [DispId(1935)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1935)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060002F4 RID: 756
		[DispId(1936)]
		UsedObjects UsedObjects { [DispId(1936)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060002F5 RID: 757
		[DispId(1937)]
		XlCalculationState CalculationState { [DispId(1937)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060002F6 RID: 758
		// (set) Token: 0x060002F7 RID: 759
		[DispId(1938)]
		XlCalculationInterruptKey CalculationInterruptKey { [DispId(1938)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1938)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060002F8 RID: 760
		[DispId(1939)]
		Watches Watches { [DispId(1939)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060002F9 RID: 761
		// (set) Token: 0x060002FA RID: 762
		[DispId(1940)]
		bool DisplayFunctionToolTips { [DispId(1940)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1940)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060002FB RID: 763
		// (set) Token: 0x060002FC RID: 764
		[DispId(1941)]
		MsoAutomationSecurity AutomationSecurity { [DispId(1941)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1941)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060002FD RID: 765
		[DispId(1942)]
		FileDialog FileDialog { [DispId(1942)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060002FE RID: 766
		[TypeLibFunc(64)]
		[DispId(1944)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy14();

		// Token: 0x060002FF RID: 767
		[DispId(1945)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CalculateFullRebuild();

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000300 RID: 768
		// (set) Token: 0x06000301 RID: 769
		[DispId(1946)]
		bool DisplayPasteOptions { [DispId(1946)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1946)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000302 RID: 770
		// (set) Token: 0x06000303 RID: 771
		[DispId(1947)]
		bool DisplayInsertOptions { [DispId(1947)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1947)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000304 RID: 772
		// (set) Token: 0x06000305 RID: 773
		[DispId(1948)]
		bool GenerateGetPivotData { [DispId(1948)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1948)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000306 RID: 774
		[DispId(1949)]
		AutoRecover AutoRecover { [DispId(1949)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000307 RID: 775
		[DispId(1950)]
		int Hwnd { [DispId(1950)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000308 RID: 776
		[DispId(1951)]
		int Hinstance { [DispId(1951)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000309 RID: 777
		[DispId(1952)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckAbort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object KeepAbort);

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600030A RID: 778
		[DispId(1954)]
		ErrorCheckingOptions ErrorCheckingOptions { [DispId(1954)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600030B RID: 779
		// (set) Token: 0x0600030C RID: 780
		[DispId(1955)]
		bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(1955)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1955)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600030D RID: 781
		[DispId(1956)]
		SmartTagRecognizers SmartTagRecognizers { [DispId(1956)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600030E RID: 782
		[DispId(1565)]
		NewFile NewWorkbook { [DispId(1565)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600030F RID: 783
		[DispId(1957)]
		SpellingOptions SpellingOptions { [DispId(1957)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000310 RID: 784
		[DispId(1958)]
		Speech Speech { [DispId(1958)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000311 RID: 785
		// (set) Token: 0x06000312 RID: 786
		[DispId(1959)]
		bool MapPaperSize { [DispId(1959)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1959)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000313 RID: 787
		// (set) Token: 0x06000314 RID: 788
		[DispId(1960)]
		bool ShowStartupDialog { [DispId(1960)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1960)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000315 RID: 789
		// (set) Token: 0x06000316 RID: 790
		[DispId(1809)]
		string DecimalSeparator { [DispId(1809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000317 RID: 791
		// (set) Token: 0x06000318 RID: 792
		[DispId(1810)]
		string ThousandsSeparator { [DispId(1810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000319 RID: 793
		// (set) Token: 0x0600031A RID: 794
		[DispId(1961)]
		bool UseSystemSeparators { [DispId(1961)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1961)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600031B RID: 795
		[DispId(1962)]
		Range ThisCell { [DispId(1962)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600031C RID: 796
		[DispId(1963)]
		RTD RTD { [DispId(1963)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600031D RID: 797
		// (set) Token: 0x0600031E RID: 798
		[DispId(2251)]
		bool DisplayDocumentActionTaskPane { [DispId(2251)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2251)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600031F RID: 799
		[DispId(2252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplayXMLSourcePane([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object XmlMap);

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000320 RID: 800
		[DispId(2254)]
		bool ArbitraryXMLSupportAvailable { [DispId(2254)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000321 RID: 801
		[TypeLibFunc(64)]
		[DispId(2255)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Support([MarshalAs(UnmanagedType.IDispatch)] [In] object Object, [In] int ID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object arg);
	}
}
