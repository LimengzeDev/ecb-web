using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020000EA RID: 234
	[TypeLibType(4304)]
	[Guid("000208D9-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Global
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000686 RID: 1670
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000687 RID: 1671
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000688 RID: 1672
		[DispId(150)]
		Application Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000689 RID: 1673
		[DispId(305)]
		Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600068A RID: 1674
		[DispId(183)]
		Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600068B RID: 1675
		[DispId(815)]
		DialogSheet ActiveDialog { [DispId(815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600068C RID: 1676
		[DispId(758)]
		MenuBar ActiveMenuBar { [DispId(758)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600068D RID: 1677
		// (set) Token: 0x0600068E RID: 1678
		[DispId(306)]
		string ActivePrinter { [LCIDConversion(0)] [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600068F RID: 1679
		[DispId(307)]
		object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000690 RID: 1680
		[DispId(759)]
		Window ActiveWindow { [DispId(759)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000691 RID: 1681
		[DispId(308)]
		Workbook ActiveWorkbook { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000692 RID: 1682
		[DispId(549)]
		AddIns AddIns { [DispId(549)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000693 RID: 1683
		[DispId(1438)]
		Assistant Assistant { [DispId(1438)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000694 RID: 1684
		[LCIDConversion(0)]
		[DispId(279)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Calculate();

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000695 RID: 1685
		[DispId(238)]
		Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000696 RID: 1686
		[DispId(121)]
		Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000697 RID: 1687
		[DispId(241)]
		Range Columns { [DispId(241)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000698 RID: 1688
		[DispId(1439)]
		CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000699 RID: 1689
		[DispId(332)]
		int DDEAppReturnCode { [DispId(332)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600069A RID: 1690
		[DispId(333)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600069B RID: 1691
		[LCIDConversion(2)]
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x0600069C RID: 1692
		[DispId(335)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.Struct)] [In] object Item, [MarshalAs(UnmanagedType.Struct)] [In] object Data);

		// Token: 0x0600069D RID: 1693
		[LCIDConversion(2)]
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x0600069E RID: 1694
		[LCIDConversion(1)]
		[DispId(337)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDETerminate([In] int Channel);

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600069F RID: 1695
		[DispId(764)]
		Sheets DialogSheets { [TypeLibFunc(64)] [DispId(764)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006A0 RID: 1696
		[DispId(1)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060006A1 RID: 1697
		[DispId(-5)]
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060006A2 RID: 1698
		[LCIDConversion(1)]
		[DispId(350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ExecuteExcel4Macro([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060006A3 RID: 1699
		[LCIDConversion(30)]
		[DispId(766)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Intersect([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060006A4 RID: 1700
		[DispId(589)]
		MenuBars MenuBars { [TypeLibFunc(64)] [DispId(589)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060006A5 RID: 1701
		[DispId(582)]
		Modules Modules { [TypeLibFunc(64)] [DispId(582)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060006A6 RID: 1702
		[DispId(442)]
		Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060006A7 RID: 1703
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060006A8 RID: 1704
		[DispId(258)]
		Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006A9 RID: 1705
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x060006AA RID: 1706
		[TypeLibFunc(1024)]
		[LCIDConversion(31)]
		[DispId(806)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Run2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060006AB RID: 1707
		[DispId(147)]
		object Selection { [DispId(147)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006AC RID: 1708
		[DispId(383)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendKeys([MarshalAs(UnmanagedType.Struct)] [In] object Keys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060006AD RID: 1709
		[DispId(485)]
		Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060006AE RID: 1710
		[DispId(776)]
		Menu ShortcutMenus { [TypeLibFunc(64)] [DispId(776)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060006AF RID: 1711
		[DispId(778)]
		Workbook ThisWorkbook { [DispId(778)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060006B0 RID: 1712
		[DispId(552)]
		Toolbars Toolbars { [DispId(552)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006B1 RID: 1713
		[LCIDConversion(30)]
		[DispId(779)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Union([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060006B2 RID: 1714
		[DispId(430)]
		Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060006B3 RID: 1715
		[DispId(572)]
		Workbooks Workbooks { [DispId(572)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060006B4 RID: 1716
		[DispId(1440)]
		WorksheetFunction WorksheetFunction { [DispId(1440)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060006B5 RID: 1717
		[DispId(494)]
		Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060006B6 RID: 1718
		[DispId(581)]
		Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060006B7 RID: 1719
		[DispId(579)]
		Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
