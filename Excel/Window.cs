using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C6 RID: 454
	[TypeLibType(4096)]
	[Guid("00020893-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface Window
	{
		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06001EFF RID: 7935
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06001F00 RID: 7936
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06001F01 RID: 7937
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001F02 RID: 7938
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x06001F03 RID: 7939
		[DispId(1115)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivateNext();

		// Token: 0x06001F04 RID: 7940
		[DispId(1116)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivatePrevious();

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06001F05 RID: 7941
		[DispId(305)]
		Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06001F06 RID: 7942
		[DispId(183)]
		Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06001F07 RID: 7943
		[DispId(642)]
		Pane ActivePane { [DispId(642)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06001F08 RID: 7944
		[DispId(307)]
		object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06001F09 RID: 7945
		// (set) Token: 0x06001F0A RID: 7946
		[DispId(139)]
		object Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001F0B RID: 7947
		[DispId(277)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06001F0C RID: 7948
		// (set) Token: 0x06001F0D RID: 7949
		[DispId(644)]
		bool DisplayFormulas { [DispId(644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06001F0E RID: 7950
		// (set) Token: 0x06001F0F RID: 7951
		[DispId(645)]
		bool DisplayGridlines { [DispId(645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06001F10 RID: 7952
		// (set) Token: 0x06001F11 RID: 7953
		[DispId(646)]
		bool DisplayHeadings { [DispId(646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06001F12 RID: 7954
		// (set) Token: 0x06001F13 RID: 7955
		[DispId(921)]
		bool DisplayHorizontalScrollBar { [DispId(921)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(921)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06001F14 RID: 7956
		// (set) Token: 0x06001F15 RID: 7957
		[DispId(647)]
		bool DisplayOutline { [DispId(647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06001F16 RID: 7958
		// (set) Token: 0x06001F17 RID: 7959
		[DispId(648)]
		bool _DisplayRightToLeft { [TypeLibFunc(1088)] [DispId(648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(648)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06001F18 RID: 7960
		// (set) Token: 0x06001F19 RID: 7961
		[DispId(922)]
		bool DisplayVerticalScrollBar { [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06001F1A RID: 7962
		// (set) Token: 0x06001F1B RID: 7963
		[DispId(923)]
		bool DisplayWorkbookTabs { [DispId(923)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(923)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06001F1C RID: 7964
		// (set) Token: 0x06001F1D RID: 7965
		[DispId(649)]
		bool DisplayZeros { [DispId(649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06001F1E RID: 7966
		// (set) Token: 0x06001F1F RID: 7967
		[DispId(1192)]
		bool EnableResize { [DispId(1192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06001F20 RID: 7968
		// (set) Token: 0x06001F21 RID: 7969
		[DispId(650)]
		bool FreezePanes { [DispId(650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06001F22 RID: 7970
		// (set) Token: 0x06001F23 RID: 7971
		[DispId(651)]
		int GridlineColor { [DispId(651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06001F24 RID: 7972
		// (set) Token: 0x06001F25 RID: 7973
		[DispId(652)]
		XlColorIndex GridlineColorIndex { [DispId(652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06001F26 RID: 7974
		// (set) Token: 0x06001F27 RID: 7975
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06001F28 RID: 7976
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001F29 RID: 7977
		[DispId(547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06001F2A RID: 7978
		// (set) Token: 0x06001F2B RID: 7979
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001F2C RID: 7980
		[DispId(280)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06001F2D RID: 7981
		// (set) Token: 0x06001F2E RID: 7982
		[DispId(623)]
		string OnWindow { [DispId(623)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(623)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06001F2F RID: 7983
		[DispId(653)]
		Panes Panes { [DispId(653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001F30 RID: 7984
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06001F31 RID: 7985
		[DispId(281)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06001F32 RID: 7986
		[DispId(1189)]
		Range RangeSelection { [DispId(1189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06001F33 RID: 7987
		// (set) Token: 0x06001F34 RID: 7988
		[DispId(654)]
		int ScrollColumn { [DispId(654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06001F35 RID: 7989
		// (set) Token: 0x06001F36 RID: 7990
		[DispId(655)]
		int ScrollRow { [DispId(655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001F37 RID: 7991
		[DispId(662)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ScrollWorkbookTabs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sheets, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06001F38 RID: 7992
		[DispId(656)]
		Sheets SelectedSheets { [DispId(656)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06001F39 RID: 7993
		[DispId(147)]
		object Selection { [DispId(147)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001F3A RID: 7994
		[DispId(548)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06001F3B RID: 7995
		// (set) Token: 0x06001F3C RID: 7996
		[DispId(657)]
		bool Split { [DispId(657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06001F3D RID: 7997
		// (set) Token: 0x06001F3E RID: 7998
		[DispId(658)]
		int SplitColumn { [DispId(658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06001F3F RID: 7999
		// (set) Token: 0x06001F40 RID: 8000
		[DispId(659)]
		double SplitHorizontal { [DispId(659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06001F41 RID: 8001
		// (set) Token: 0x06001F42 RID: 8002
		[DispId(660)]
		int SplitRow { [DispId(660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06001F43 RID: 8003
		// (set) Token: 0x06001F44 RID: 8004
		[DispId(661)]
		double SplitVertical { [DispId(661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06001F45 RID: 8005
		// (set) Token: 0x06001F46 RID: 8006
		[DispId(673)]
		double TabRatio { [DispId(673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06001F47 RID: 8007
		// (set) Token: 0x06001F48 RID: 8008
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06001F49 RID: 8009
		[DispId(108)]
		XlWindowType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06001F4A RID: 8010
		[DispId(389)]
		double UsableHeight { [DispId(389)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06001F4B RID: 8011
		[DispId(390)]
		double UsableWidth { [DispId(390)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06001F4C RID: 8012
		// (set) Token: 0x06001F4D RID: 8013
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06001F4E RID: 8014
		[DispId(1118)]
		Range VisibleRange { [DispId(1118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06001F4F RID: 8015
		// (set) Token: 0x06001F50 RID: 8016
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06001F51 RID: 8017
		[DispId(1119)]
		int WindowNumber { [DispId(1119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06001F52 RID: 8018
		// (set) Token: 0x06001F53 RID: 8019
		[DispId(396)]
		XlWindowState WindowState { [DispId(396)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(396)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06001F54 RID: 8020
		// (set) Token: 0x06001F55 RID: 8021
		[DispId(663)]
		object Zoom { [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06001F56 RID: 8022
		// (set) Token: 0x06001F57 RID: 8023
		[DispId(1194)]
		XlWindowView View { [DispId(1194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06001F58 RID: 8024
		// (set) Token: 0x06001F59 RID: 8025
		[DispId(1774)]
		bool DisplayRightToLeft { [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001F5A RID: 8026
		[DispId(1776)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsX([In] int Points);

		// Token: 0x06001F5B RID: 8027
		[DispId(1777)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsY([In] int Points);

		// Token: 0x06001F5C RID: 8028
		[DispId(1778)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RangeFromPoint([In] int x, [In] int y);

		// Token: 0x06001F5D RID: 8029
		[DispId(1781)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScrollIntoView([In] int Left, [In] int Top, [In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start);
	}
}
