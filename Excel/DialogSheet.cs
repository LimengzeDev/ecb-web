using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000226 RID: 550
	[TypeLibType(4112)]
	[Guid("000208AF-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface DialogSheet
	{
		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x06002ED2 RID: 11986
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06002ED3 RID: 11987
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06002ED4 RID: 11988
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002ED5 RID: 11989
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06002ED6 RID: 11990
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06002ED7 RID: 11991
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06002ED8 RID: 11992
		[DispId(1373)]
		string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06002ED9 RID: 11993
		// (set) Token: 0x06002EDA RID: 11994
		[DispId(-2147418112)]
		string _CodeName { [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06002EDB RID: 11995
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002EDC RID: 11996
		[DispId(637)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06002EDD RID: 11997
		// (set) Token: 0x06002EDE RID: 11998
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06002EDF RID: 11999
		[DispId(502)]
		object Next { [DispId(502)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06002EE0 RID: 12000
		// (set) Token: 0x06002EE1 RID: 12001
		[DispId(628)]
		string OnDoubleClick { [TypeLibFunc(64)] [DispId(628)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(628)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06002EE2 RID: 12002
		// (set) Token: 0x06002EE3 RID: 12003
		[DispId(1031)]
		string OnSheetActivate { [DispId(1031)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1031)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06002EE4 RID: 12004
		// (set) Token: 0x06002EE5 RID: 12005
		[DispId(1081)]
		string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06002EE6 RID: 12006
		[DispId(998)]
		PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06002EE7 RID: 12007
		[DispId(503)]
		object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002EE8 RID: 12008
		[DispId(905)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06002EE9 RID: 12009
		[DispId(281)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06002EEA RID: 12010
		[DispId(282)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x06002EEB RID: 12011
		[DispId(292)]
		bool ProtectContents { [DispId(292)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x06002EEC RID: 12012
		[DispId(293)]
		bool ProtectDrawingObjects { [DispId(293)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x06002EED RID: 12013
		[DispId(1159)]
		bool ProtectionMode { [DispId(1159)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x06002EEE RID: 12014
		[DispId(294)]
		bool ProtectScenarios { [DispId(294)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002EEF RID: 12015
		[TypeLibFunc(1088)]
		[DispId(284)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06002EF0 RID: 12016
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06002EF1 RID: 12017
		[DispId(285)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x06002EF2 RID: 12018
		// (set) Token: 0x06002EF3 RID: 12019
		[DispId(558)]
		XlSheetVisibility Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06002EF4 RID: 12020
		[DispId(1377)]
		Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002EF5 RID: 12021
		[DispId(65565)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy29();

		// Token: 0x06002EF6 RID: 12022
		[DispId(760)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002EF7 RID: 12023
		[DispId(65567)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy31();

		// Token: 0x06002EF8 RID: 12024
		[TypeLibFunc(1089)]
		[DispId(65568)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy32();

		// Token: 0x06002EF9 RID: 12025
		[TypeLibFunc(64)]
		[DispId(557)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002EFA RID: 12026
		[TypeLibFunc(1089)]
		[DispId(65570)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy34();

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x06002EFB RID: 12027
		// (set) Token: 0x06002EFC RID: 12028
		[DispId(1424)]
		bool EnableCalculation { [DispId(1424)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1424)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002EFD RID: 12029
		[DispId(65572)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy36();

		// Token: 0x06002EFE RID: 12030
		[DispId(1060)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002EFF RID: 12031
		[DispId(824)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F00 RID: 12032
		[DispId(505)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x06002F01 RID: 12033
		[TypeLibFunc(1089)]
		[DispId(65576)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy40();

		// Token: 0x06002F02 RID: 12034
		[TypeLibFunc(1089)]
		[DispId(65577)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy41();

		// Token: 0x06002F03 RID: 12035
		[DispId(65578)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy42();

		// Token: 0x06002F04 RID: 12036
		[DispId(65579)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy43();

		// Token: 0x06002F05 RID: 12037
		[DispId(65580)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy44();

		// Token: 0x06002F06 RID: 12038
		[TypeLibFunc(1089)]
		[DispId(65581)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy45();

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06002F07 RID: 12039
		// (set) Token: 0x06002F08 RID: 12040
		[DispId(643)]
		bool DisplayAutomaticPageBreaks { [DispId(643)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(643)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002F09 RID: 12041
		[DispId(772)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F0A RID: 12042
		[DispId(88)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F0B RID: 12043
		[DispId(836)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06002F0C RID: 12044
		// (set) Token: 0x06002F0D RID: 12045
		[DispId(1156)]
		bool EnableAutoFilter { [DispId(1156)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1156)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06002F0E RID: 12046
		// (set) Token: 0x06002F0F RID: 12047
		[DispId(1425)]
		XlEnableSelection EnableSelection { [DispId(1425)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1425)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06002F10 RID: 12048
		// (set) Token: 0x06002F11 RID: 12049
		[DispId(1157)]
		bool EnableOutlining { [DispId(1157)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1157)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06002F12 RID: 12050
		// (set) Token: 0x06002F13 RID: 12051
		[DispId(1158)]
		bool EnablePivotTable { [DispId(1158)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1158)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002F14 RID: 12052
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06002F15 RID: 12053
		[DispId(-5)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06002F16 RID: 12054
		[DispId(65592)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy56();

		// Token: 0x06002F17 RID: 12055
		[DispId(1426)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ResetAllPageBreaks();

		// Token: 0x06002F18 RID: 12056
		[DispId(834)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F19 RID: 12057
		[TypeLibFunc(64)]
		[DispId(1113)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F1A RID: 12058
		[TypeLibFunc(64)]
		[DispId(841)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F1B RID: 12059
		[TypeLibFunc(64)]
		[DispId(767)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F1C RID: 12060
		[DispId(832)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x06002F1D RID: 12061
		[DispId(442)]
		Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F1E RID: 12062
		[DispId(799)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F1F RID: 12063
		[DispId(65601)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy65();

		// Token: 0x06002F20 RID: 12064
		[DispId(65602)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy66();

		// Token: 0x06002F21 RID: 12065
		[TypeLibFunc(1089)]
		[DispId(65603)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy67();

		// Token: 0x06002F22 RID: 12066
		[DispId(826)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F23 RID: 12067
		[TypeLibFunc(1089)]
		[DispId(65605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy69();

		// Token: 0x06002F24 RID: 12068
		[DispId(801)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F25 RID: 12069
		[DispId(211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x06002F26 RID: 12070
		[TypeLibFunc(1088)]
		[DispId(1027)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel);

		// Token: 0x06002F27 RID: 12071
		[TypeLibFunc(64)]
		[DispId(771)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F28 RID: 12072
		[TypeLibFunc(1089)]
		[DispId(65610)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy74();

		// Token: 0x06002F29 RID: 12073
		[TypeLibFunc(1089)]
		[DispId(65611)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy75();

		// Token: 0x06002F2A RID: 12074
		[TypeLibFunc(1089)]
		[DispId(65612)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy76();

		// Token: 0x06002F2B RID: 12075
		[DispId(774)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F2C RID: 12076
		[TypeLibFunc(1089)]
		[DispId(65614)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy78();

		// Token: 0x06002F2D RID: 12077
		[DispId(65615)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy79();

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x06002F2E RID: 12078
		// (set) Token: 0x06002F2F RID: 12079
		[DispId(1433)]
		string ScrollArea { [DispId(1433)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1433)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002F30 RID: 12080
		[TypeLibFunc(64)]
		[DispId(830)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F31 RID: 12081
		[DispId(65618)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy82();

		// Token: 0x06002F32 RID: 12082
		[TypeLibFunc(1089)]
		[DispId(65619)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy83();

		// Token: 0x06002F33 RID: 12083
		[DispId(838)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F34 RID: 12084
		[TypeLibFunc(1089)]
		[DispId(65621)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy85();

		// Token: 0x06002F35 RID: 12085
		[TypeLibFunc(1089)]
		[DispId(65622)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy86();

		// Token: 0x06002F36 RID: 12086
		[DispId(777)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002F37 RID: 12087
		[TypeLibFunc(1089)]
		[DispId(65624)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy88();

		// Token: 0x06002F38 RID: 12088
		[DispId(65625)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy89();

		// Token: 0x06002F39 RID: 12089
		[TypeLibFunc(1089)]
		[DispId(65626)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy90();

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x06002F3A RID: 12090
		[DispId(1418)]
		HPageBreaks HPageBreaks { [DispId(1418)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x06002F3B RID: 12091
		[DispId(1419)]
		VPageBreaks VPageBreaks { [DispId(1419)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06002F3C RID: 12092
		[DispId(1434)]
		QueryTables QueryTables { [DispId(1434)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06002F3D RID: 12093
		// (set) Token: 0x06002F3E RID: 12094
		[DispId(1435)]
		bool DisplayPageBreaks { [DispId(1435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06002F3F RID: 12095
		[DispId(575)]
		Comments Comments { [DispId(575)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06002F40 RID: 12096
		[DispId(1393)]
		Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F41 RID: 12097
		[DispId(1436)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearCircles();

		// Token: 0x06002F42 RID: 12098
		[DispId(1437)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CircleInvalid();

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06002F43 RID: 12099
		// (set) Token: 0x06002F44 RID: 12100
		[DispId(648)]
		int _DisplayRightToLeft { [TypeLibFunc(1088)] [DispId(648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(648)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06002F45 RID: 12101
		[DispId(793)]
		AutoFilter AutoFilter { [DispId(793)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x06002F46 RID: 12102
		// (set) Token: 0x06002F47 RID: 12103
		[DispId(1774)]
		bool DisplayRightToLeft { [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x06002F48 RID: 12104
		[DispId(1816)]
		Scripts Scripts { [DispId(1816)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F49 RID: 12105
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06002F4A RID: 12106
		[DispId(1817)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreFinalYaa, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellScript);

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06002F4B RID: 12107
		[DispId(1041)]
		Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x06002F4C RID: 12108
		[DispId(2021)]
		MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F4D RID: 12109
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x06002F4E RID: 12110
		[DispId(2030)]
		CustomProperties CustomProperties { [DispId(2030)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x06002F4F RID: 12111
		[DispId(2016)]
		SmartTags SmartTags { [DispId(2016)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x06002F50 RID: 12112
		[DispId(176)]
		Protection Protection { [DispId(176)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F51 RID: 12113
		[DispId(1928)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NoHTMLFormatting);

		// Token: 0x06002F52 RID: 12114
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowSorting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFiltering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowUsingPivotTables);

		// Token: 0x06002F53 RID: 12115
		[DispId(65649)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy113();

		// Token: 0x06002F54 RID: 12116
		[DispId(65650)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy114();

		// Token: 0x06002F55 RID: 12117
		[DispId(65651)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy115();

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x06002F56 RID: 12118
		// (set) Token: 0x06002F57 RID: 12119
		[DispId(857)]
		object DefaultButton { [DispId(857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x06002F58 RID: 12120
		[DispId(839)]
		DialogFrame DialogFrame { [TypeLibFunc(64)] [DispId(839)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F59 RID: 12121
		[DispId(828)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object EditBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x06002F5A RID: 12122
		// (set) Token: 0x06002F5B RID: 12123
		[DispId(814)]
		object Focus { [DispId(814)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(814)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002F5C RID: 12124
		[DispId(813)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Hide([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Cancel);

		// Token: 0x06002F5D RID: 12125
		[DispId(496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Show();
	}
}
