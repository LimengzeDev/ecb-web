using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Excel
{
	// Token: 0x020002AF RID: 687
	[ClassInterface(0)]
	[ComSourceInterfaces("Excel.AppEvents\0\0")]
	[Guid("00024500-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public class ApplicationClass : _Application, Application, AppEvents_Event
	{
		// Token: 0x060038F9 RID: 14585
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ApplicationClass();

		// Token: 0x17001CC4 RID: 7364
		// (get) Token: 0x060038FA RID: 14586
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CC5 RID: 7365
		// (get) Token: 0x060038FB RID: 14587
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CC6 RID: 7366
		// (get) Token: 0x060038FC RID: 14588
		[DispId(150)]
		public virtual extern Application Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CC7 RID: 7367
		// (get) Token: 0x060038FD RID: 14589
		[DispId(305)]
		public virtual extern Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CC8 RID: 7368
		// (get) Token: 0x060038FE RID: 14590
		[DispId(183)]
		public virtual extern Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CC9 RID: 7369
		// (get) Token: 0x060038FF RID: 14591
		[DispId(815)]
		public virtual extern DialogSheet ActiveDialog { [TypeLibFunc(64)] [DispId(815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CCA RID: 7370
		// (get) Token: 0x06003900 RID: 14592
		[DispId(758)]
		public virtual extern MenuBar ActiveMenuBar { [TypeLibFunc(64)] [DispId(758)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CCB RID: 7371
		// (get) Token: 0x06003901 RID: 14593
		// (set) Token: 0x06003902 RID: 14594
		[DispId(306)]
		public virtual extern string ActivePrinter { [DispId(306)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CCC RID: 7372
		// (get) Token: 0x06003903 RID: 14595
		[DispId(307)]
		public virtual extern object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001CCD RID: 7373
		// (get) Token: 0x06003904 RID: 14596
		[DispId(759)]
		public virtual extern Window ActiveWindow { [DispId(759)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CCE RID: 7374
		// (get) Token: 0x06003905 RID: 14597
		[DispId(308)]
		public virtual extern Workbook ActiveWorkbook { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CCF RID: 7375
		// (get) Token: 0x06003906 RID: 14598
		[DispId(549)]
		public virtual extern AddIns AddIns { [TypeLibFunc(1024)] [DispId(549)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CD0 RID: 7376
		// (get) Token: 0x06003907 RID: 14599
		[DispId(1438)]
		public virtual extern Assistant Assistant { [DispId(1438)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003908 RID: 14600
		[DispId(279)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Calculate();

		// Token: 0x17001CD1 RID: 7377
		// (get) Token: 0x06003909 RID: 14601
		[DispId(238)]
		public virtual extern Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CD2 RID: 7378
		// (get) Token: 0x0600390A RID: 14602
		[DispId(121)]
		public virtual extern Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CD3 RID: 7379
		// (get) Token: 0x0600390B RID: 14603
		[DispId(241)]
		public virtual extern Range Columns { [DispId(241)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CD4 RID: 7380
		// (get) Token: 0x0600390C RID: 14604
		[DispId(1439)]
		public virtual extern CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CD5 RID: 7381
		// (get) Token: 0x0600390D RID: 14605
		[DispId(332)]
		public virtual extern int DDEAppReturnCode { [LCIDConversion(0)] [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600390E RID: 14606
		[DispId(333)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600390F RID: 14607
		[DispId(334)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x06003910 RID: 14608
		[DispId(335)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.Struct)] [In] object Item, [MarshalAs(UnmanagedType.Struct)] [In] object Data);

		// Token: 0x06003911 RID: 14609
		[LCIDConversion(2)]
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x06003912 RID: 14610
		[DispId(337)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x17001CD6 RID: 7382
		// (get) Token: 0x06003913 RID: 14611
		[DispId(764)]
		public virtual extern Sheets DialogSheets { [DispId(764)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003914 RID: 14612
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06003915 RID: 14613
		[DispId(-5)]
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06003916 RID: 14614
		[LCIDConversion(1)]
		[DispId(350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ExecuteExcel4Macro([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06003917 RID: 14615
		[DispId(766)]
		[LCIDConversion(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Intersect([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001CD7 RID: 7383
		// (get) Token: 0x06003918 RID: 14616
		[DispId(589)]
		public virtual extern MenuBars MenuBars { [TypeLibFunc(64)] [DispId(589)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CD8 RID: 7384
		// (get) Token: 0x06003919 RID: 14617
		[DispId(582)]
		public virtual extern Modules Modules { [DispId(582)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CD9 RID: 7385
		// (get) Token: 0x0600391A RID: 14618
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CDA RID: 7386
		// (get) Token: 0x0600391B RID: 14619
		[DispId(197)]
		public virtual extern Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CDB RID: 7387
		// (get) Token: 0x0600391C RID: 14620
		[DispId(258)]
		public virtual extern Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600391D RID: 14621
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x0600391E RID: 14622
		[TypeLibFunc(1024)]
		[DispId(806)]
		[LCIDConversion(31)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Run2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001CDC RID: 7388
		// (get) Token: 0x0600391F RID: 14623
		[DispId(147)]
		public virtual extern object Selection { [DispId(147)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003920 RID: 14624
		[LCIDConversion(2)]
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendKeys([MarshalAs(UnmanagedType.Struct)] [In] object Keys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x17001CDD RID: 7389
		// (get) Token: 0x06003921 RID: 14625
		[DispId(485)]
		public virtual extern Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CDE RID: 7390
		// (get) Token: 0x06003922 RID: 14626
		[DispId(776)]
		public virtual extern Menu ShortcutMenus { [TypeLibFunc(64)] [DispId(776)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CDF RID: 7391
		// (get) Token: 0x06003923 RID: 14627
		[DispId(778)]
		public virtual extern Workbook ThisWorkbook { [DispId(778)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CE0 RID: 7392
		// (get) Token: 0x06003924 RID: 14628
		[DispId(552)]
		public virtual extern Toolbars Toolbars { [DispId(552)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003925 RID: 14629
		[LCIDConversion(30)]
		[DispId(779)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Union([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001CE1 RID: 7393
		// (get) Token: 0x06003926 RID: 14630
		[DispId(430)]
		public virtual extern Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CE2 RID: 7394
		// (get) Token: 0x06003927 RID: 14631
		[DispId(572)]
		public virtual extern Workbooks Workbooks { [DispId(572)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CE3 RID: 7395
		// (get) Token: 0x06003928 RID: 14632
		[DispId(1440)]
		public virtual extern WorksheetFunction WorksheetFunction { [DispId(1440)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CE4 RID: 7396
		// (get) Token: 0x06003929 RID: 14633
		[DispId(494)]
		public virtual extern Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CE5 RID: 7397
		// (get) Token: 0x0600392A RID: 14634
		[DispId(581)]
		public virtual extern Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CE6 RID: 7398
		// (get) Token: 0x0600392B RID: 14635
		[DispId(579)]
		public virtual extern Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600392C RID: 14636
		[DispId(1095)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ActivateMicrosoftApp([In] XlMSApplication Index);

		// Token: 0x0600392D RID: 14637
		[DispId(216)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddChartAutoFormat([MarshalAs(UnmanagedType.Struct)] [In] object Chart, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description);

		// Token: 0x0600392E RID: 14638
		[DispId(780)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddCustomList([MarshalAs(UnmanagedType.Struct)] [In] object ListArray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ByRow);

		// Token: 0x17001CE7 RID: 7399
		// (get) Token: 0x0600392F RID: 14639
		// (set) Token: 0x06003930 RID: 14640
		[DispId(930)]
		public virtual extern bool AlertBeforeOverwriting { [LCIDConversion(0)] [DispId(930)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(930)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CE8 RID: 7400
		// (get) Token: 0x06003931 RID: 14641
		// (set) Token: 0x06003932 RID: 14642
		[DispId(313)]
		public virtual extern string AltStartupPath { [DispId(313)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(313)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CE9 RID: 7401
		// (get) Token: 0x06003933 RID: 14643
		// (set) Token: 0x06003934 RID: 14644
		[DispId(992)]
		public virtual extern bool AskToUpdateLinks { [LCIDConversion(0)] [DispId(992)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(992)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CEA RID: 7402
		// (get) Token: 0x06003935 RID: 14645
		// (set) Token: 0x06003936 RID: 14646
		[DispId(1180)]
		public virtual extern bool EnableAnimations { [DispId(1180)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1180)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CEB RID: 7403
		// (get) Token: 0x06003937 RID: 14647
		[DispId(1145)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(1145)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CEC RID: 7404
		// (get) Token: 0x06003938 RID: 14648
		[DispId(314)]
		public virtual extern int Build { [LCIDConversion(0)] [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CED RID: 7405
		// (get) Token: 0x06003939 RID: 14649
		// (set) Token: 0x0600393A RID: 14650
		[DispId(315)]
		public virtual extern bool CalculateBeforeSave { [DispId(315)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CEE RID: 7406
		// (get) Token: 0x0600393B RID: 14651
		// (set) Token: 0x0600393C RID: 14652
		[DispId(316)]
		public virtual extern XlCalculation Calculation { [DispId(316)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CEF RID: 7407
		// (get) Token: 0x0600393D RID: 14653
		[DispId(317)]
		public virtual extern object Caller { [DispId(317)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001CF0 RID: 7408
		// (get) Token: 0x0600393E RID: 14654
		[DispId(318)]
		public virtual extern bool CanPlaySounds { [LCIDConversion(0)] [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CF1 RID: 7409
		// (get) Token: 0x0600393F RID: 14655
		[DispId(319)]
		public virtual extern bool CanRecordSounds { [DispId(319)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CF2 RID: 7410
		// (get) Token: 0x06003940 RID: 14656
		// (set) Token: 0x06003941 RID: 14657
		[DispId(139)]
		public virtual extern string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CF3 RID: 7411
		// (get) Token: 0x06003942 RID: 14658
		// (set) Token: 0x06003943 RID: 14659
		[DispId(320)]
		public virtual extern bool CellDragAndDrop { [DispId(320)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003944 RID: 14660
		[LCIDConversion(1)]
		[DispId(1086)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern double CentimetersToPoints([In] double Centimeters);

		// Token: 0x06003945 RID: 14661
		[DispId(505)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase);

		// Token: 0x17001CF4 RID: 7412
		// (get) Token: 0x06003946 RID: 14662
		[DispId(321)]
		public virtual extern object ClipboardFormats { [DispId(321)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001CF5 RID: 7413
		// (get) Token: 0x06003947 RID: 14663
		// (set) Token: 0x06003948 RID: 14664
		[DispId(322)]
		public virtual extern bool DisplayClipboardWindow { [LCIDConversion(0)] [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(322)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CF6 RID: 7414
		// (get) Token: 0x06003949 RID: 14665
		// (set) Token: 0x0600394A RID: 14666
		[DispId(365)]
		public virtual extern bool ColorButtons { [TypeLibFunc(64)] [DispId(365)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(365)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CF7 RID: 7415
		// (get) Token: 0x0600394B RID: 14667
		// (set) Token: 0x0600394C RID: 14668
		[DispId(323)]
		public virtual extern XlCommandUnderlines CommandUnderlines { [LCIDConversion(0)] [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CF8 RID: 7416
		// (get) Token: 0x0600394D RID: 14669
		// (set) Token: 0x0600394E RID: 14670
		[DispId(324)]
		public virtual extern bool ConstrainNumeric { [DispId(324)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600394F RID: 14671
		[LCIDConversion(5)]
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ConvertFormula([MarshalAs(UnmanagedType.Struct)] [In] object Formula, [In] XlReferenceStyle FromReferenceStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToReferenceStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToAbsolute, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RelativeTo);

		// Token: 0x17001CF9 RID: 7417
		// (get) Token: 0x06003950 RID: 14672
		// (set) Token: 0x06003951 RID: 14673
		[DispId(991)]
		public virtual extern bool CopyObjectsWithCells { [LCIDConversion(0)] [DispId(991)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(991)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CFA RID: 7418
		// (get) Token: 0x06003952 RID: 14674
		// (set) Token: 0x06003953 RID: 14675
		[DispId(1161)]
		public virtual extern XlMousePointer Cursor { [DispId(1161)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1161)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CFB RID: 7419
		// (get) Token: 0x06003954 RID: 14676
		[DispId(787)]
		public virtual extern int CustomListCount { [LCIDConversion(0)] [DispId(787)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CFC RID: 7420
		// (get) Token: 0x06003955 RID: 14677
		// (set) Token: 0x06003956 RID: 14678
		[DispId(330)]
		public virtual extern XlCutCopyMode CutCopyMode { [DispId(330)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(330)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CFD RID: 7421
		// (get) Token: 0x06003957 RID: 14679
		// (set) Token: 0x06003958 RID: 14680
		[DispId(331)]
		public virtual extern int DataEntryMode { [LCIDConversion(0)] [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(331)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003959 RID: 14681
		[TypeLibFunc(64)]
		[DispId(1782)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy1([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4);

		// Token: 0x0600395A RID: 14682
		[TypeLibFunc(64)]
		[DispId(1783)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8);

		// Token: 0x0600395B RID: 14683
		[DispId(1784)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy3();

		// Token: 0x0600395C RID: 14684
		[TypeLibFunc(64)]
		[DispId(1785)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy4([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15);

		// Token: 0x0600395D RID: 14685
		[TypeLibFunc(64)]
		[DispId(1786)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy5([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13);

		// Token: 0x0600395E RID: 14686
		[DispId(1787)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy6();

		// Token: 0x0600395F RID: 14687
		[DispId(1788)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy7();

		// Token: 0x06003960 RID: 14688
		[DispId(1789)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy8([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1);

		// Token: 0x06003961 RID: 14689
		[TypeLibFunc(64)]
		[DispId(1790)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy9();

		// Token: 0x06003962 RID: 14690
		[TypeLibFunc(64)]
		[DispId(1791)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Dummy10([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object arg);

		// Token: 0x06003963 RID: 14691
		[DispId(1792)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy11();

		// Token: 0x17001CFE RID: 7422
		// (get) Token: 0x06003964 RID: 14692
		[DispId(0)]
		[IndexerName("_Default")]
		public virtual extern string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001CFF RID: 7423
		// (get) Token: 0x06003965 RID: 14693
		// (set) Token: 0x06003966 RID: 14694
		[DispId(1038)]
		public virtual extern string DefaultFilePath { [LCIDConversion(0)] [DispId(1038)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(1038)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003967 RID: 14695
		[LCIDConversion(1)]
		[DispId(217)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteChartAutoFormat([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06003968 RID: 14696
		[DispId(783)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteCustomList([In] int ListNum);

		// Token: 0x17001D00 RID: 7424
		// (get) Token: 0x06003969 RID: 14697
		[DispId(761)]
		public virtual extern Dialogs Dialogs { [DispId(761)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D01 RID: 7425
		// (get) Token: 0x0600396A RID: 14698
		// (set) Token: 0x0600396B RID: 14699
		[DispId(343)]
		public virtual extern bool DisplayAlerts { [LCIDConversion(0)] [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D02 RID: 7426
		// (get) Token: 0x0600396C RID: 14700
		// (set) Token: 0x0600396D RID: 14701
		[DispId(344)]
		public virtual extern bool DisplayFormulaBar { [DispId(344)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D03 RID: 7427
		// (get) Token: 0x0600396E RID: 14702
		// (set) Token: 0x0600396F RID: 14703
		[DispId(1061)]
		public virtual extern bool DisplayFullScreen { [DispId(1061)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1061)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D04 RID: 7428
		// (get) Token: 0x06003970 RID: 14704
		// (set) Token: 0x06003971 RID: 14705
		[DispId(345)]
		public virtual extern bool DisplayNoteIndicator { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D05 RID: 7429
		// (get) Token: 0x06003972 RID: 14706
		// (set) Token: 0x06003973 RID: 14707
		[DispId(1196)]
		public virtual extern XlCommentDisplayMode DisplayCommentIndicator { [DispId(1196)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1196)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D06 RID: 7430
		// (get) Token: 0x06003974 RID: 14708
		// (set) Token: 0x06003975 RID: 14709
		[DispId(927)]
		public virtual extern bool DisplayExcel4Menus { [DispId(927)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(927)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D07 RID: 7431
		// (get) Token: 0x06003976 RID: 14710
		// (set) Token: 0x06003977 RID: 14711
		[DispId(926)]
		public virtual extern bool DisplayRecentFiles { [DispId(926)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(926)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D08 RID: 7432
		// (get) Token: 0x06003978 RID: 14712
		// (set) Token: 0x06003979 RID: 14713
		[DispId(346)]
		public virtual extern bool DisplayScrollBars { [DispId(346)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D09 RID: 7433
		// (get) Token: 0x0600397A RID: 14714
		// (set) Token: 0x0600397B RID: 14715
		[DispId(347)]
		public virtual extern bool DisplayStatusBar { [LCIDConversion(0)] [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(347)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600397C RID: 14716
		[DispId(349)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoubleClick();

		// Token: 0x17001D0A RID: 7434
		// (get) Token: 0x0600397D RID: 14717
		// (set) Token: 0x0600397E RID: 14718
		[DispId(929)]
		public virtual extern bool EditDirectlyInCell { [DispId(929)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(929)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D0B RID: 7435
		// (get) Token: 0x0600397F RID: 14719
		// (set) Token: 0x06003980 RID: 14720
		[DispId(1179)]
		public virtual extern bool EnableAutoComplete { [DispId(1179)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1179)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D0C RID: 7436
		// (get) Token: 0x06003981 RID: 14721
		// (set) Token: 0x06003982 RID: 14722
		[DispId(1096)]
		public virtual extern XlEnableCancelKey EnableCancelKey { [LCIDConversion(0)] [DispId(1096)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1096)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D0D RID: 7437
		// (get) Token: 0x06003983 RID: 14723
		// (set) Token: 0x06003984 RID: 14724
		[DispId(1197)]
		public virtual extern bool EnableSound { [DispId(1197)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1197)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D0E RID: 7438
		// (get) Token: 0x06003985 RID: 14725
		// (set) Token: 0x06003986 RID: 14726
		[DispId(1064)]
		public virtual extern bool EnableTipWizard { [TypeLibFunc(64)] [DispId(1064)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1064)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D0F RID: 7439
		// (get) Token: 0x06003987 RID: 14727
		[DispId(931)]
		public virtual extern object FileConverters { [LCIDConversion(2)] [DispId(931)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001D10 RID: 7440
		// (get) Token: 0x06003988 RID: 14728
		[DispId(1200)]
		public virtual extern FileSearch FileSearch { [DispId(1200)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D11 RID: 7441
		// (get) Token: 0x06003989 RID: 14729
		[DispId(1201)]
		public virtual extern IFind FileFind { [DispId(1201)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600398A RID: 14730
		[TypeLibFunc(1088)]
		[LCIDConversion(0)]
		[DispId(1068)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FindFile();

		// Token: 0x17001D12 RID: 7442
		// (get) Token: 0x0600398B RID: 14731
		// (set) Token: 0x0600398C RID: 14732
		[DispId(351)]
		public virtual extern bool FixedDecimal { [LCIDConversion(0)] [DispId(351)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(351)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D13 RID: 7443
		// (get) Token: 0x0600398D RID: 14733
		// (set) Token: 0x0600398E RID: 14734
		[DispId(352)]
		public virtual extern int FixedDecimalPlaces { [LCIDConversion(0)] [DispId(352)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(352)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600398F RID: 14735
		[DispId(786)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetCustomListContents([In] int ListNum);

		// Token: 0x06003990 RID: 14736
		[LCIDConversion(1)]
		[DispId(785)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int GetCustomListNum([MarshalAs(UnmanagedType.Struct)] [In] object ListArray);

		// Token: 0x06003991 RID: 14737
		[DispId(1075)]
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetOpenFilename([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFilter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ButtonText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MultiSelect);

		// Token: 0x06003992 RID: 14738
		[DispId(1076)]
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetSaveAsFilename([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object InitialFilename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFilter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ButtonText);

		// Token: 0x06003993 RID: 14739
		[DispId(475)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Goto([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scroll);

		// Token: 0x17001D14 RID: 7444
		// (get) Token: 0x06003994 RID: 14740
		// (set) Token: 0x06003995 RID: 14741
		[DispId(123)]
		public virtual extern double Height { [DispId(123)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003996 RID: 14742
		[LCIDConversion(2)]
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID);

		// Token: 0x17001D15 RID: 7445
		// (get) Token: 0x06003997 RID: 14743
		// (set) Token: 0x06003998 RID: 14744
		[DispId(356)]
		public virtual extern bool IgnoreRemoteRequests { [LCIDConversion(0)] [DispId(356)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(356)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003999 RID: 14745
		[DispId(1087)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern double InchesToPoints([In] double Inches);

		// Token: 0x0600399A RID: 14746
		[DispId(357)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object InputBox([MarshalAs(UnmanagedType.BStr)] [In] string Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17001D16 RID: 7446
		// (get) Token: 0x0600399B RID: 14747
		// (set) Token: 0x0600399C RID: 14748
		[DispId(361)]
		public virtual extern bool Interactive { [LCIDConversion(0)] [DispId(361)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(361)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D17 RID: 7447
		// (get) Token: 0x0600399D RID: 14749
		[DispId(362)]
		public virtual extern object International { [DispId(362)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001D18 RID: 7448
		// (get) Token: 0x0600399E RID: 14750
		// (set) Token: 0x0600399F RID: 14751
		[DispId(363)]
		public virtual extern bool Iteration { [LCIDConversion(0)] [DispId(363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D19 RID: 7449
		// (get) Token: 0x060039A0 RID: 14752
		// (set) Token: 0x060039A1 RID: 14753
		[DispId(364)]
		public virtual extern bool LargeButtons { [TypeLibFunc(64)] [DispId(364)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(364)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D1A RID: 7450
		// (get) Token: 0x060039A2 RID: 14754
		// (set) Token: 0x060039A3 RID: 14755
		[DispId(127)]
		public virtual extern double Left { [LCIDConversion(0)] [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D1B RID: 7451
		// (get) Token: 0x060039A4 RID: 14756
		[DispId(366)]
		public virtual extern string LibraryPath { [LCIDConversion(0)] [DispId(366)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060039A5 RID: 14757
		[DispId(1135)]
		[LCIDConversion(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MacroOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasMenu, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StatusBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile);

		// Token: 0x060039A6 RID: 14758
		[DispId(945)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MailLogoff();

		// Token: 0x060039A7 RID: 14759
		[LCIDConversion(3)]
		[DispId(943)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MailLogon([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DownloadNewMail);

		// Token: 0x17001D1C RID: 7452
		// (get) Token: 0x060039A8 RID: 14760
		[DispId(942)]
		public virtual extern object MailSession { [LCIDConversion(0)] [DispId(942)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001D1D RID: 7453
		// (get) Token: 0x060039A9 RID: 14761
		[DispId(971)]
		public virtual extern XlMailSystem MailSystem { [LCIDConversion(0)] [DispId(971)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D1E RID: 7454
		// (get) Token: 0x060039AA RID: 14762
		[DispId(367)]
		public virtual extern bool MathCoprocessorAvailable { [DispId(367)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D1F RID: 7455
		// (get) Token: 0x060039AB RID: 14763
		// (set) Token: 0x060039AC RID: 14764
		[DispId(368)]
		public virtual extern double MaxChange { [DispId(368)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(368)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D20 RID: 7456
		// (get) Token: 0x060039AD RID: 14765
		// (set) Token: 0x060039AE RID: 14766
		[DispId(369)]
		public virtual extern int MaxIterations { [LCIDConversion(0)] [DispId(369)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D21 RID: 7457
		// (get) Token: 0x060039AF RID: 14767
		[DispId(370)]
		public virtual extern int MemoryFree { [DispId(370)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D22 RID: 7458
		// (get) Token: 0x060039B0 RID: 14768
		[DispId(371)]
		public virtual extern int MemoryTotal { [DispId(371)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D23 RID: 7459
		// (get) Token: 0x060039B1 RID: 14769
		[DispId(372)]
		public virtual extern int MemoryUsed { [DispId(372)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D24 RID: 7460
		// (get) Token: 0x060039B2 RID: 14770
		[DispId(373)]
		public virtual extern bool MouseAvailable { [LCIDConversion(0)] [DispId(373)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D25 RID: 7461
		// (get) Token: 0x060039B3 RID: 14771
		// (set) Token: 0x060039B4 RID: 14772
		[DispId(374)]
		public virtual extern bool MoveAfterReturn { [LCIDConversion(0)] [DispId(374)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(374)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D26 RID: 7462
		// (get) Token: 0x060039B5 RID: 14773
		// (set) Token: 0x060039B6 RID: 14774
		[DispId(1144)]
		public virtual extern XlDirection MoveAfterReturnDirection { [LCIDConversion(0)] [DispId(1144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D27 RID: 7463
		// (get) Token: 0x060039B7 RID: 14775
		[DispId(1202)]
		public virtual extern RecentFiles RecentFiles { [DispId(1202)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D28 RID: 7464
		// (get) Token: 0x060039B8 RID: 14776
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060039B9 RID: 14777
		[LCIDConversion(0)]
		[DispId(972)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Workbook NextLetter();

		// Token: 0x17001D29 RID: 7465
		// (get) Token: 0x060039BA RID: 14778
		[DispId(388)]
		public virtual extern string NetworkTemplatesPath { [DispId(388)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D2A RID: 7466
		// (get) Token: 0x060039BB RID: 14779
		[DispId(1203)]
		public virtual extern ODBCErrors ODBCErrors { [DispId(1203)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D2B RID: 7467
		// (get) Token: 0x060039BC RID: 14780
		// (set) Token: 0x060039BD RID: 14781
		[DispId(1204)]
		public virtual extern int ODBCTimeout { [DispId(1204)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D2C RID: 7468
		// (get) Token: 0x060039BE RID: 14782
		// (set) Token: 0x060039BF RID: 14783
		[DispId(625)]
		public virtual extern string OnCalculate { [TypeLibFunc(64)] [DispId(625)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(625)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D2D RID: 7469
		// (get) Token: 0x060039C0 RID: 14784
		// (set) Token: 0x060039C1 RID: 14785
		[DispId(629)]
		public virtual extern string OnData { [DispId(629)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(629)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D2E RID: 7470
		// (get) Token: 0x060039C2 RID: 14786
		// (set) Token: 0x060039C3 RID: 14787
		[DispId(628)]
		public virtual extern string OnDoubleClick { [DispId(628)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(628)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D2F RID: 7471
		// (get) Token: 0x060039C4 RID: 14788
		// (set) Token: 0x060039C5 RID: 14789
		[DispId(627)]
		public virtual extern string OnEntry { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(627)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(627)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060039C6 RID: 14790
		[LCIDConversion(2)]
		[DispId(626)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnKey([MarshalAs(UnmanagedType.BStr)] [In] string Key, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Procedure);

		// Token: 0x060039C7 RID: 14791
		[DispId(769)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnRepeat([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure);

		// Token: 0x17001D30 RID: 7472
		// (get) Token: 0x060039C8 RID: 14792
		// (set) Token: 0x060039C9 RID: 14793
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [TypeLibFunc(64)] [DispId(1031)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D31 RID: 7473
		// (get) Token: 0x060039CA RID: 14794
		// (set) Token: 0x060039CB RID: 14795
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060039CC RID: 14796
		[DispId(624)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnTime([MarshalAs(UnmanagedType.Struct)] [In] object EarliestTime, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LatestTime, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Schedule);

		// Token: 0x060039CD RID: 14797
		[DispId(770)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnUndo([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure);

		// Token: 0x17001D32 RID: 7474
		// (get) Token: 0x060039CE RID: 14798
		// (set) Token: 0x060039CF RID: 14799
		[DispId(623)]
		public virtual extern string OnWindow { [LCIDConversion(0)] [DispId(623)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(623)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D33 RID: 7475
		// (get) Token: 0x060039D0 RID: 14800
		[DispId(375)]
		public virtual extern string OperatingSystem { [DispId(375)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D34 RID: 7476
		// (get) Token: 0x060039D1 RID: 14801
		[DispId(376)]
		public virtual extern string OrganizationName { [LCIDConversion(0)] [DispId(376)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D35 RID: 7477
		// (get) Token: 0x060039D2 RID: 14802
		[DispId(291)]
		public virtual extern string Path { [DispId(291)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D36 RID: 7478
		// (get) Token: 0x060039D3 RID: 14803
		[DispId(377)]
		public virtual extern string PathSeparator { [LCIDConversion(0)] [DispId(377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D37 RID: 7479
		// (get) Token: 0x060039D4 RID: 14804
		[DispId(378)]
		public virtual extern object PreviousSelections { [DispId(378)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001D38 RID: 7480
		// (get) Token: 0x060039D5 RID: 14805
		// (set) Token: 0x060039D6 RID: 14806
		[DispId(1205)]
		public virtual extern bool PivotTableSelection { [DispId(1205)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1205)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D39 RID: 7481
		// (get) Token: 0x060039D7 RID: 14807
		// (set) Token: 0x060039D8 RID: 14808
		[DispId(1062)]
		public virtual extern bool PromptForSummaryInfo { [LCIDConversion(0)] [DispId(1062)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1062)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060039D9 RID: 14809
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Quit();

		// Token: 0x060039DA RID: 14810
		[LCIDConversion(2)]
		[DispId(773)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecordMacro([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BasicCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object XlmCode);

		// Token: 0x17001D3A RID: 7482
		// (get) Token: 0x060039DB RID: 14811
		[DispId(379)]
		public virtual extern bool RecordRelative { [DispId(379)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D3B RID: 7483
		// (get) Token: 0x060039DC RID: 14812
		// (set) Token: 0x060039DD RID: 14813
		[DispId(380)]
		public virtual extern XlReferenceStyle ReferenceStyle { [LCIDConversion(0)] [DispId(380)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(380)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D3C RID: 7484
		// (get) Token: 0x060039DE RID: 14814
		[DispId(775)]
		public virtual extern object RegisteredFunctions { [LCIDConversion(2)] [DispId(775)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060039DF RID: 14815
		[DispId(30)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool RegisterXLL([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x060039E0 RID: 14816
		[LCIDConversion(0)]
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Repeat();

		// Token: 0x060039E1 RID: 14817
		[DispId(928)]
		[LCIDConversion(0)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetTipWizard();

		// Token: 0x17001D3D RID: 7485
		// (get) Token: 0x060039E2 RID: 14818
		// (set) Token: 0x060039E3 RID: 14819
		[DispId(1206)]
		public virtual extern bool RollZoom { [DispId(1206)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1206)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060039E4 RID: 14820
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(283)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x060039E5 RID: 14821
		[LCIDConversion(1)]
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveWorkspace([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x17001D3E RID: 7486
		// (get) Token: 0x060039E6 RID: 14822
		// (set) Token: 0x060039E7 RID: 14823
		[DispId(382)]
		public virtual extern bool ScreenUpdating { [LCIDConversion(0)] [DispId(382)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(382)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060039E8 RID: 14824
		[DispId(219)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultChart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FormatName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery);

		// Token: 0x17001D3F RID: 7487
		// (get) Token: 0x060039E9 RID: 14825
		// (set) Token: 0x060039EA RID: 14826
		[DispId(993)]
		public virtual extern int SheetsInNewWorkbook { [LCIDConversion(0)] [DispId(993)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(993)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D40 RID: 7488
		// (get) Token: 0x060039EB RID: 14827
		// (set) Token: 0x060039EC RID: 14828
		[DispId(1207)]
		public virtual extern bool ShowChartTipNames { [DispId(1207)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1207)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D41 RID: 7489
		// (get) Token: 0x060039ED RID: 14829
		// (set) Token: 0x060039EE RID: 14830
		[DispId(1208)]
		public virtual extern bool ShowChartTipValues { [DispId(1208)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1208)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D42 RID: 7490
		// (get) Token: 0x060039EF RID: 14831
		// (set) Token: 0x060039F0 RID: 14832
		[DispId(924)]
		public virtual extern string StandardFont { [LCIDConversion(0)] [DispId(924)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(924)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D43 RID: 7491
		// (get) Token: 0x060039F1 RID: 14833
		// (set) Token: 0x060039F2 RID: 14834
		[DispId(925)]
		public virtual extern double StandardFontSize { [LCIDConversion(0)] [DispId(925)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(925)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D44 RID: 7492
		// (get) Token: 0x060039F3 RID: 14835
		[DispId(385)]
		public virtual extern string StartupPath { [DispId(385)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D45 RID: 7493
		// (get) Token: 0x060039F4 RID: 14836
		// (set) Token: 0x060039F5 RID: 14837
		[DispId(386)]
		public virtual extern object StatusBar { [LCIDConversion(0)] [DispId(386)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(386)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001D46 RID: 7494
		// (get) Token: 0x060039F6 RID: 14838
		[DispId(381)]
		public virtual extern string TemplatesPath { [LCIDConversion(0)] [DispId(381)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D47 RID: 7495
		// (get) Token: 0x060039F7 RID: 14839
		// (set) Token: 0x060039F8 RID: 14840
		[DispId(387)]
		public virtual extern bool ShowToolTips { [DispId(387)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(387)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D48 RID: 7496
		// (get) Token: 0x060039F9 RID: 14841
		// (set) Token: 0x060039FA RID: 14842
		[DispId(126)]
		public virtual extern double Top { [LCIDConversion(0)] [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D49 RID: 7497
		// (get) Token: 0x060039FB RID: 14843
		// (set) Token: 0x060039FC RID: 14844
		[DispId(1209)]
		public virtual extern XlFileFormat DefaultSaveFormat { [DispId(1209)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1209)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D4A RID: 7498
		// (get) Token: 0x060039FD RID: 14845
		// (set) Token: 0x060039FE RID: 14846
		[DispId(310)]
		public virtual extern string TransitionMenuKey { [LCIDConversion(0)] [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(310)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D4B RID: 7499
		// (get) Token: 0x060039FF RID: 14847
		// (set) Token: 0x06003A00 RID: 14848
		[DispId(311)]
		public virtual extern int TransitionMenuKeyAction { [LCIDConversion(0)] [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D4C RID: 7500
		// (get) Token: 0x06003A01 RID: 14849
		// (set) Token: 0x06003A02 RID: 14850
		[DispId(312)]
		public virtual extern bool TransitionNavigKeys { [DispId(312)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003A03 RID: 14851
		[LCIDConversion(0)]
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Undo();

		// Token: 0x17001D4D RID: 7501
		// (get) Token: 0x06003A04 RID: 14852
		[DispId(389)]
		public virtual extern double UsableHeight { [DispId(389)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D4E RID: 7502
		// (get) Token: 0x06003A05 RID: 14853
		[DispId(390)]
		public virtual extern double UsableWidth { [LCIDConversion(0)] [DispId(390)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D4F RID: 7503
		// (get) Token: 0x06003A06 RID: 14854
		// (set) Token: 0x06003A07 RID: 14855
		[DispId(1210)]
		public virtual extern bool UserControl { [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D50 RID: 7504
		// (get) Token: 0x06003A08 RID: 14856
		// (set) Token: 0x06003A09 RID: 14857
		[DispId(391)]
		public virtual extern string UserName { [DispId(391)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(391)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D51 RID: 7505
		// (get) Token: 0x06003A0A RID: 14858
		[DispId(6)]
		public virtual extern string Value { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D52 RID: 7506
		// (get) Token: 0x06003A0B RID: 14859
		[DispId(1211)]
		public virtual extern VBE VBE { [DispId(1211)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D53 RID: 7507
		// (get) Token: 0x06003A0C RID: 14860
		[DispId(392)]
		public virtual extern string Version { [DispId(392)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D54 RID: 7508
		// (get) Token: 0x06003A0D RID: 14861
		// (set) Token: 0x06003A0E RID: 14862
		[DispId(558)]
		public virtual extern bool Visible { [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003A0F RID: 14863
		[LCIDConversion(1)]
		[DispId(788)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Volatile([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Volatile);

		// Token: 0x06003A10 RID: 14864
		[DispId(393)]
		[LCIDConversion(1)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Wait([MarshalAs(UnmanagedType.Struct)] [In] object Time);

		// Token: 0x17001D55 RID: 7509
		// (get) Token: 0x06003A11 RID: 14865
		// (set) Token: 0x06003A12 RID: 14866
		[DispId(122)]
		public virtual extern double Width { [DispId(122)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D56 RID: 7510
		// (get) Token: 0x06003A13 RID: 14867
		[DispId(395)]
		public virtual extern bool WindowsForPens { [LCIDConversion(0)] [DispId(395)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D57 RID: 7511
		// (get) Token: 0x06003A14 RID: 14868
		// (set) Token: 0x06003A15 RID: 14869
		[DispId(396)]
		public virtual extern XlWindowState WindowState { [DispId(396)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(396)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D58 RID: 7512
		// (get) Token: 0x06003A16 RID: 14870
		// (set) Token: 0x06003A17 RID: 14871
		[DispId(2)]
		public virtual extern int UILanguage { [TypeLibFunc(64)] [DispId(2)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(2)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D59 RID: 7513
		// (get) Token: 0x06003A18 RID: 14872
		// (set) Token: 0x06003A19 RID: 14873
		[DispId(229)]
		public virtual extern int DefaultSheetDirection { [LCIDConversion(0)] [DispId(229)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(229)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D5A RID: 7514
		// (get) Token: 0x06003A1A RID: 14874
		// (set) Token: 0x06003A1B RID: 14875
		[DispId(232)]
		public virtual extern int CursorMovement { [LCIDConversion(0)] [DispId(232)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(232)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D5B RID: 7515
		// (get) Token: 0x06003A1C RID: 14876
		// (set) Token: 0x06003A1D RID: 14877
		[DispId(233)]
		public virtual extern bool ControlCharacters { [DispId(233)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(233)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003A1E RID: 14878
		[LCIDConversion(30)]
		[DispId(169)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _WSFunction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001D5C RID: 7516
		// (get) Token: 0x06003A1F RID: 14879
		// (set) Token: 0x06003A20 RID: 14880
		[DispId(1212)]
		public virtual extern bool EnableEvents { [DispId(1212)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1212)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D5D RID: 7517
		// (get) Token: 0x06003A21 RID: 14881
		// (set) Token: 0x06003A22 RID: 14882
		[DispId(1213)]
		public virtual extern bool DisplayInfoWindow { [DispId(1213)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1213)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003A23 RID: 14883
		[LCIDConversion(1)]
		[DispId(1770)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Wait([MarshalAs(UnmanagedType.Struct)] [In] object Time);

		// Token: 0x17001D5E RID: 7518
		// (get) Token: 0x06003A24 RID: 14884
		// (set) Token: 0x06003A25 RID: 14885
		[DispId(1793)]
		public virtual extern bool ExtendList { [DispId(1793)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1793)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D5F RID: 7519
		// (get) Token: 0x06003A26 RID: 14886
		[DispId(1794)]
		public virtual extern OLEDBErrors OLEDBErrors { [DispId(1794)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003A27 RID: 14887
		[DispId(1795)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetPhonetic([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text);

		// Token: 0x17001D60 RID: 7520
		// (get) Token: 0x06003A28 RID: 14888
		[DispId(1796)]
		public virtual extern COMAddIns COMAddIns { [DispId(1796)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D61 RID: 7521
		// (get) Token: 0x06003A29 RID: 14889
		[DispId(1797)]
		public virtual extern DefaultWebOptions DefaultWebOptions { [DispId(1797)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D62 RID: 7522
		// (get) Token: 0x06003A2A RID: 14890
		[DispId(1798)]
		public virtual extern string ProductCode { [DispId(1798)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D63 RID: 7523
		// (get) Token: 0x06003A2B RID: 14891
		[DispId(1799)]
		public virtual extern string UserLibraryPath { [DispId(1799)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D64 RID: 7524
		// (get) Token: 0x06003A2C RID: 14892
		// (set) Token: 0x06003A2D RID: 14893
		[DispId(1800)]
		public virtual extern bool AutoPercentEntry { [DispId(1800)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1800)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D65 RID: 7525
		// (get) Token: 0x06003A2E RID: 14894
		[DispId(1801)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(1801)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D66 RID: 7526
		// (get) Token: 0x06003A2F RID: 14895
		[DispId(1802)]
		public virtual extern object Dummy101 { [DispId(1802)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003A30 RID: 14896
		[DispId(1803)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy12([MarshalAs(UnmanagedType.Interface)] [In] PivotTable p1, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable p2);

		// Token: 0x17001D67 RID: 7527
		// (get) Token: 0x06003A31 RID: 14897
		[DispId(1804)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(1804)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003A32 RID: 14898
		[DispId(1805)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CalculateFull();

		// Token: 0x06003A33 RID: 14899
		[DispId(1771)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool FindFile();

		// Token: 0x17001D68 RID: 7528
		// (get) Token: 0x06003A34 RID: 14900
		[DispId(1806)]
		public virtual extern int CalculationVersion { [DispId(1806)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D69 RID: 7529
		// (get) Token: 0x06003A35 RID: 14901
		// (set) Token: 0x06003A36 RID: 14902
		[DispId(1807)]
		public virtual extern bool ShowWindowsInTaskbar { [DispId(1807)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1807)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D6A RID: 7530
		// (get) Token: 0x06003A37 RID: 14903
		// (set) Token: 0x06003A38 RID: 14904
		[DispId(1808)]
		public virtual extern MsoFeatureInstall FeatureInstall { [DispId(1808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D6B RID: 7531
		// (get) Token: 0x06003A39 RID: 14905
		[DispId(1932)]
		public virtual extern bool Ready { [DispId(1932)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003A3A RID: 14906
		[TypeLibFunc(64)]
		[DispId(1933)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy13([MarshalAs(UnmanagedType.Struct)] [In] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17001D6C RID: 7532
		// (get) Token: 0x06003A3B RID: 14907
		// (set) Token: 0x06003A3C RID: 14908
		[DispId(1934)]
		public virtual extern CellFormat FindFormat { [DispId(1934)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1934)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17001D6D RID: 7533
		// (get) Token: 0x06003A3D RID: 14909
		// (set) Token: 0x06003A3E RID: 14910
		[DispId(1935)]
		public virtual extern CellFormat ReplaceFormat { [DispId(1935)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1935)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17001D6E RID: 7534
		// (get) Token: 0x06003A3F RID: 14911
		[DispId(1936)]
		public virtual extern UsedObjects UsedObjects { [DispId(1936)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D6F RID: 7535
		// (get) Token: 0x06003A40 RID: 14912
		[DispId(1937)]
		public virtual extern XlCalculationState CalculationState { [DispId(1937)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D70 RID: 7536
		// (get) Token: 0x06003A41 RID: 14913
		// (set) Token: 0x06003A42 RID: 14914
		[DispId(1938)]
		public virtual extern XlCalculationInterruptKey CalculationInterruptKey { [DispId(1938)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1938)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D71 RID: 7537
		// (get) Token: 0x06003A43 RID: 14915
		[DispId(1939)]
		public virtual extern Watches Watches { [DispId(1939)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D72 RID: 7538
		// (get) Token: 0x06003A44 RID: 14916
		// (set) Token: 0x06003A45 RID: 14917
		[DispId(1940)]
		public virtual extern bool DisplayFunctionToolTips { [DispId(1940)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1940)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D73 RID: 7539
		// (get) Token: 0x06003A46 RID: 14918
		// (set) Token: 0x06003A47 RID: 14919
		[DispId(1941)]
		public virtual extern MsoAutomationSecurity AutomationSecurity { [DispId(1941)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1941)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D74 RID: 7540
		// (get) Token: 0x06003A48 RID: 14920
		[DispId(1942)]
		public virtual extern FileDialog FileDialog { [DispId(1942)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003A49 RID: 14921
		[DispId(1944)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy14();

		// Token: 0x06003A4A RID: 14922
		[DispId(1945)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CalculateFullRebuild();

		// Token: 0x17001D75 RID: 7541
		// (get) Token: 0x06003A4B RID: 14923
		// (set) Token: 0x06003A4C RID: 14924
		[DispId(1946)]
		public virtual extern bool DisplayPasteOptions { [DispId(1946)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1946)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D76 RID: 7542
		// (get) Token: 0x06003A4D RID: 14925
		// (set) Token: 0x06003A4E RID: 14926
		[DispId(1947)]
		public virtual extern bool DisplayInsertOptions { [DispId(1947)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1947)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D77 RID: 7543
		// (get) Token: 0x06003A4F RID: 14927
		// (set) Token: 0x06003A50 RID: 14928
		[DispId(1948)]
		public virtual extern bool GenerateGetPivotData { [DispId(1948)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1948)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D78 RID: 7544
		// (get) Token: 0x06003A51 RID: 14929
		[DispId(1949)]
		public virtual extern AutoRecover AutoRecover { [DispId(1949)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D79 RID: 7545
		// (get) Token: 0x06003A52 RID: 14930
		[DispId(1950)]
		public virtual extern int Hwnd { [DispId(1950)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D7A RID: 7546
		// (get) Token: 0x06003A53 RID: 14931
		[DispId(1951)]
		public virtual extern int Hinstance { [DispId(1951)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003A54 RID: 14932
		[DispId(1952)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckAbort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object KeepAbort);

		// Token: 0x17001D7B RID: 7547
		// (get) Token: 0x06003A55 RID: 14933
		[DispId(1954)]
		public virtual extern ErrorCheckingOptions ErrorCheckingOptions { [DispId(1954)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D7C RID: 7548
		// (get) Token: 0x06003A56 RID: 14934
		// (set) Token: 0x06003A57 RID: 14935
		[DispId(1955)]
		public virtual extern bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(1955)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1955)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D7D RID: 7549
		// (get) Token: 0x06003A58 RID: 14936
		[DispId(1956)]
		public virtual extern SmartTagRecognizers SmartTagRecognizers { [DispId(1956)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D7E RID: 7550
		// (get) Token: 0x06003A59 RID: 14937
		[DispId(1565)]
		public virtual extern NewFile NewWorkbook { [DispId(1565)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D7F RID: 7551
		// (get) Token: 0x06003A5A RID: 14938
		[DispId(1957)]
		public virtual extern SpellingOptions SpellingOptions { [DispId(1957)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D80 RID: 7552
		// (get) Token: 0x06003A5B RID: 14939
		[DispId(1958)]
		public virtual extern Speech Speech { [DispId(1958)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D81 RID: 7553
		// (get) Token: 0x06003A5C RID: 14940
		// (set) Token: 0x06003A5D RID: 14941
		[DispId(1959)]
		public virtual extern bool MapPaperSize { [DispId(1959)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1959)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D82 RID: 7554
		// (get) Token: 0x06003A5E RID: 14942
		// (set) Token: 0x06003A5F RID: 14943
		[DispId(1960)]
		public virtual extern bool ShowStartupDialog { [DispId(1960)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1960)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D83 RID: 7555
		// (get) Token: 0x06003A60 RID: 14944
		// (set) Token: 0x06003A61 RID: 14945
		[DispId(1809)]
		public virtual extern string DecimalSeparator { [DispId(1809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D84 RID: 7556
		// (get) Token: 0x06003A62 RID: 14946
		// (set) Token: 0x06003A63 RID: 14947
		[DispId(1810)]
		public virtual extern string ThousandsSeparator { [DispId(1810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D85 RID: 7557
		// (get) Token: 0x06003A64 RID: 14948
		// (set) Token: 0x06003A65 RID: 14949
		[DispId(1961)]
		public virtual extern bool UseSystemSeparators { [DispId(1961)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1961)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D86 RID: 7558
		// (get) Token: 0x06003A66 RID: 14950
		[DispId(1962)]
		public virtual extern Range ThisCell { [DispId(1962)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D87 RID: 7559
		// (get) Token: 0x06003A67 RID: 14951
		[DispId(1963)]
		public virtual extern RTD RTD { [DispId(1963)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D88 RID: 7560
		// (get) Token: 0x06003A68 RID: 14952
		// (set) Token: 0x06003A69 RID: 14953
		[DispId(2251)]
		public virtual extern bool DisplayDocumentActionTaskPane { [DispId(2251)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2251)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003A6A RID: 14954
		[DispId(2252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisplayXMLSourcePane([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object XmlMap);

		// Token: 0x17001D89 RID: 7561
		// (get) Token: 0x06003A6B RID: 14955
		[DispId(2254)]
		public virtual extern bool ArbitraryXMLSupportAvailable { [DispId(2254)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003A6C RID: 14956
		[DispId(2255)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Support([MarshalAs(UnmanagedType.IDispatch)] [In] object Object, [In] int ID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object arg);

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06003A6D RID: 14957
		// (remove) Token: 0x06003A6E RID: 14958
		public virtual extern event AppEvents_NewWorkbookEventHandler AppEvents_Event_NewWorkbook;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06003A6F RID: 14959
		// (remove) Token: 0x06003A70 RID: 14960
		public virtual extern event AppEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06003A71 RID: 14961
		// (remove) Token: 0x06003A72 RID: 14962
		public virtual extern event AppEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06003A73 RID: 14963
		// (remove) Token: 0x06003A74 RID: 14964
		public virtual extern event AppEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06003A75 RID: 14965
		// (remove) Token: 0x06003A76 RID: 14966
		public virtual extern event AppEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06003A77 RID: 14967
		// (remove) Token: 0x06003A78 RID: 14968
		public virtual extern event AppEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06003A79 RID: 14969
		// (remove) Token: 0x06003A7A RID: 14970
		public virtual extern event AppEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06003A7B RID: 14971
		// (remove) Token: 0x06003A7C RID: 14972
		public virtual extern event AppEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06003A7D RID: 14973
		// (remove) Token: 0x06003A7E RID: 14974
		public virtual extern event AppEvents_WorkbookOpenEventHandler WorkbookOpen;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06003A7F RID: 14975
		// (remove) Token: 0x06003A80 RID: 14976
		public virtual extern event AppEvents_WorkbookActivateEventHandler WorkbookActivate;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06003A81 RID: 14977
		// (remove) Token: 0x06003A82 RID: 14978
		public virtual extern event AppEvents_WorkbookDeactivateEventHandler WorkbookDeactivate;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06003A83 RID: 14979
		// (remove) Token: 0x06003A84 RID: 14980
		public virtual extern event AppEvents_WorkbookBeforeCloseEventHandler WorkbookBeforeClose;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06003A85 RID: 14981
		// (remove) Token: 0x06003A86 RID: 14982
		public virtual extern event AppEvents_WorkbookBeforeSaveEventHandler WorkbookBeforeSave;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06003A87 RID: 14983
		// (remove) Token: 0x06003A88 RID: 14984
		public virtual extern event AppEvents_WorkbookBeforePrintEventHandler WorkbookBeforePrint;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06003A89 RID: 14985
		// (remove) Token: 0x06003A8A RID: 14986
		public virtual extern event AppEvents_WorkbookNewSheetEventHandler WorkbookNewSheet;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06003A8B RID: 14987
		// (remove) Token: 0x06003A8C RID: 14988
		public virtual extern event AppEvents_WorkbookAddinInstallEventHandler WorkbookAddinInstall;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06003A8D RID: 14989
		// (remove) Token: 0x06003A8E RID: 14990
		public virtual extern event AppEvents_WorkbookAddinUninstallEventHandler WorkbookAddinUninstall;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06003A8F RID: 14991
		// (remove) Token: 0x06003A90 RID: 14992
		public virtual extern event AppEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06003A91 RID: 14993
		// (remove) Token: 0x06003A92 RID: 14994
		public virtual extern event AppEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06003A93 RID: 14995
		// (remove) Token: 0x06003A94 RID: 14996
		public virtual extern event AppEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06003A95 RID: 14997
		// (remove) Token: 0x06003A96 RID: 14998
		public virtual extern event AppEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06003A97 RID: 14999
		// (remove) Token: 0x06003A98 RID: 15000
		public virtual extern event AppEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06003A99 RID: 15001
		// (remove) Token: 0x06003A9A RID: 15002
		public virtual extern event AppEvents_WorkbookPivotTableCloseConnectionEventHandler WorkbookPivotTableCloseConnection;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06003A9B RID: 15003
		// (remove) Token: 0x06003A9C RID: 15004
		public virtual extern event AppEvents_WorkbookPivotTableOpenConnectionEventHandler WorkbookPivotTableOpenConnection;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06003A9D RID: 15005
		// (remove) Token: 0x06003A9E RID: 15006
		public virtual extern event AppEvents_WorkbookSyncEventHandler WorkbookSync;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06003A9F RID: 15007
		// (remove) Token: 0x06003AA0 RID: 15008
		public virtual extern event AppEvents_WorkbookBeforeXmlImportEventHandler WorkbookBeforeXmlImport;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06003AA1 RID: 15009
		// (remove) Token: 0x06003AA2 RID: 15010
		public virtual extern event AppEvents_WorkbookAfterXmlImportEventHandler WorkbookAfterXmlImport;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06003AA3 RID: 15011
		// (remove) Token: 0x06003AA4 RID: 15012
		public virtual extern event AppEvents_WorkbookBeforeXmlExportEventHandler WorkbookBeforeXmlExport;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06003AA5 RID: 15013
		// (remove) Token: 0x06003AA6 RID: 15014
		public virtual extern event AppEvents_WorkbookAfterXmlExportEventHandler WorkbookAfterXmlExport;
	}
}
