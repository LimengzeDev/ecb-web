using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020002EB RID: 747
	[TypeLibType(27)]
	[ClassInterface(0)]
	[Guid("00020812-0000-0000-C000-000000000046")]
	[ComImport]
	public class GlobalClass : _Global, Global
	{
		// Token: 0x06003CCD RID: 15565
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern GlobalClass();

		// Token: 0x17001E09 RID: 7689
		// (get) Token: 0x06003CCE RID: 15566
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E0A RID: 7690
		// (get) Token: 0x06003CCF RID: 15567
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E0B RID: 7691
		// (get) Token: 0x06003CD0 RID: 15568
		[DispId(150)]
		public virtual extern Application Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E0C RID: 7692
		// (get) Token: 0x06003CD1 RID: 15569
		[DispId(305)]
		public virtual extern Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E0D RID: 7693
		// (get) Token: 0x06003CD2 RID: 15570
		[DispId(183)]
		public virtual extern Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E0E RID: 7694
		// (get) Token: 0x06003CD3 RID: 15571
		[DispId(815)]
		public virtual extern DialogSheet ActiveDialog { [TypeLibFunc(64)] [DispId(815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E0F RID: 7695
		// (get) Token: 0x06003CD4 RID: 15572
		[DispId(758)]
		public virtual extern MenuBar ActiveMenuBar { [TypeLibFunc(64)] [DispId(758)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E10 RID: 7696
		// (get) Token: 0x06003CD5 RID: 15573
		// (set) Token: 0x06003CD6 RID: 15574
		[DispId(306)]
		public virtual extern string ActivePrinter { [DispId(306)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E11 RID: 7697
		// (get) Token: 0x06003CD7 RID: 15575
		[DispId(307)]
		public virtual extern object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E12 RID: 7698
		// (get) Token: 0x06003CD8 RID: 15576
		[DispId(759)]
		public virtual extern Window ActiveWindow { [DispId(759)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E13 RID: 7699
		// (get) Token: 0x06003CD9 RID: 15577
		[DispId(308)]
		public virtual extern Workbook ActiveWorkbook { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E14 RID: 7700
		// (get) Token: 0x06003CDA RID: 15578
		[DispId(549)]
		public virtual extern AddIns AddIns { [TypeLibFunc(1024)] [DispId(549)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E15 RID: 7701
		// (get) Token: 0x06003CDB RID: 15579
		[DispId(1438)]
		public virtual extern Assistant Assistant { [DispId(1438)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003CDC RID: 15580
		[DispId(279)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Calculate();

		// Token: 0x17001E16 RID: 7702
		// (get) Token: 0x06003CDD RID: 15581
		[DispId(238)]
		public virtual extern Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E17 RID: 7703
		// (get) Token: 0x06003CDE RID: 15582
		[DispId(121)]
		public virtual extern Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E18 RID: 7704
		// (get) Token: 0x06003CDF RID: 15583
		[DispId(241)]
		public virtual extern Range Columns { [DispId(241)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E19 RID: 7705
		// (get) Token: 0x06003CE0 RID: 15584
		[DispId(1439)]
		public virtual extern CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E1A RID: 7706
		// (get) Token: 0x06003CE1 RID: 15585
		[DispId(332)]
		public virtual extern int DDEAppReturnCode { [LCIDConversion(0)] [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003CE2 RID: 15586
		[LCIDConversion(2)]
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06003CE3 RID: 15587
		[DispId(334)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x06003CE4 RID: 15588
		[LCIDConversion(3)]
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.Struct)] [In] object Item, [MarshalAs(UnmanagedType.Struct)] [In] object Data);

		// Token: 0x06003CE5 RID: 15589
		[DispId(336)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x06003CE6 RID: 15590
		[DispId(337)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x17001E1B RID: 7707
		// (get) Token: 0x06003CE7 RID: 15591
		[DispId(764)]
		public virtual extern Sheets DialogSheets { [DispId(764)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003CE8 RID: 15592
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06003CE9 RID: 15593
		[DispId(-5)]
		[TypeLibFunc(1024)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06003CEA RID: 15594
		[DispId(350)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ExecuteExcel4Macro([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06003CEB RID: 15595
		[DispId(766)]
		[LCIDConversion(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Intersect([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001E1C RID: 7708
		// (get) Token: 0x06003CEC RID: 15596
		[DispId(589)]
		public virtual extern MenuBars MenuBars { [TypeLibFunc(64)] [DispId(589)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E1D RID: 7709
		// (get) Token: 0x06003CED RID: 15597
		[DispId(582)]
		public virtual extern Modules Modules { [DispId(582)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E1E RID: 7710
		// (get) Token: 0x06003CEE RID: 15598
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E1F RID: 7711
		// (get) Token: 0x06003CEF RID: 15599
		[DispId(197)]
		public virtual extern Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E20 RID: 7712
		// (get) Token: 0x06003CF0 RID: 15600
		[DispId(258)]
		public virtual extern Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003CF1 RID: 15601
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x06003CF2 RID: 15602
		[TypeLibFunc(1024)]
		[DispId(806)]
		[LCIDConversion(31)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Run2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001E21 RID: 7713
		// (get) Token: 0x06003CF3 RID: 15603
		[DispId(147)]
		public virtual extern object Selection { [LCIDConversion(0)] [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003CF4 RID: 15604
		[DispId(383)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendKeys([MarshalAs(UnmanagedType.Struct)] [In] object Keys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x17001E22 RID: 7714
		// (get) Token: 0x06003CF5 RID: 15605
		[DispId(485)]
		public virtual extern Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E23 RID: 7715
		// (get) Token: 0x06003CF6 RID: 15606
		[DispId(776)]
		public virtual extern Menu ShortcutMenus { [DispId(776)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E24 RID: 7716
		// (get) Token: 0x06003CF7 RID: 15607
		[DispId(778)]
		public virtual extern Workbook ThisWorkbook { [DispId(778)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E25 RID: 7717
		// (get) Token: 0x06003CF8 RID: 15608
		[DispId(552)]
		public virtual extern Toolbars Toolbars { [TypeLibFunc(64)] [DispId(552)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003CF9 RID: 15609
		[LCIDConversion(30)]
		[DispId(779)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Union([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001E26 RID: 7718
		// (get) Token: 0x06003CFA RID: 15610
		[DispId(430)]
		public virtual extern Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E27 RID: 7719
		// (get) Token: 0x06003CFB RID: 15611
		[DispId(572)]
		public virtual extern Workbooks Workbooks { [DispId(572)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E28 RID: 7720
		// (get) Token: 0x06003CFC RID: 15612
		[DispId(1440)]
		public virtual extern WorksheetFunction WorksheetFunction { [DispId(1440)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E29 RID: 7721
		// (get) Token: 0x06003CFD RID: 15613
		[DispId(494)]
		public virtual extern Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E2A RID: 7722
		// (get) Token: 0x06003CFE RID: 15614
		[DispId(581)]
		public virtual extern Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E2B RID: 7723
		// (get) Token: 0x06003CFF RID: 15615
		[DispId(579)]
		public virtual extern Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
