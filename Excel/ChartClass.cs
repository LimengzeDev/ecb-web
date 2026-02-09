using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020002CF RID: 719
	[ComSourceInterfaces("Excel.ChartEvents\0\0")]
	[Guid("00020821-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class ChartClass : _Chart, Chart, ChartEvents_Event
	{
		// Token: 0x06003B1B RID: 15131
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ChartClass();

		// Token: 0x17001D8A RID: 7562
		// (get) Token: 0x06003B1C RID: 15132
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D8B RID: 7563
		// (get) Token: 0x06003B1D RID: 15133
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D8C RID: 7564
		// (get) Token: 0x06003B1E RID: 15134
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003B1F RID: 15135
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x06003B20 RID: 15136
		[DispId(551)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06003B21 RID: 15137
		[LCIDConversion(0)]
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x17001D8D RID: 7565
		// (get) Token: 0x06003B22 RID: 15138
		[DispId(1373)]
		public virtual extern string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D8E RID: 7566
		// (get) Token: 0x06003B23 RID: 15139
		// (set) Token: 0x06003B24 RID: 15140
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D8F RID: 7567
		// (get) Token: 0x06003B25 RID: 15141
		[DispId(486)]
		public virtual extern int Index { [LCIDConversion(0)] [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003B26 RID: 15142
		[LCIDConversion(2)]
		[DispId(637)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17001D90 RID: 7568
		// (get) Token: 0x06003B27 RID: 15143
		// (set) Token: 0x06003B28 RID: 15144
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D91 RID: 7569
		// (get) Token: 0x06003B29 RID: 15145
		[DispId(502)]
		public virtual extern object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001D92 RID: 7570
		// (get) Token: 0x06003B2A RID: 15146
		// (set) Token: 0x06003B2B RID: 15147
		[DispId(628)]
		public virtual extern string OnDoubleClick { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(628)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(628)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D93 RID: 7571
		// (get) Token: 0x06003B2C RID: 15148
		// (set) Token: 0x06003B2D RID: 15149
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [LCIDConversion(0)] [DispId(1031)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D94 RID: 7572
		// (get) Token: 0x06003B2E RID: 15150
		// (set) Token: 0x06003B2F RID: 15151
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D95 RID: 7573
		// (get) Token: 0x06003B30 RID: 15152
		[DispId(998)]
		public virtual extern PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D96 RID: 7574
		// (get) Token: 0x06003B31 RID: 15153
		[DispId(503)]
		public virtual extern object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003B32 RID: 15154
		[TypeLibFunc(1088)]
		[LCIDConversion(7)]
		[DispId(905)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06003B33 RID: 15155
		[DispId(281)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06003B34 RID: 15156
		[LCIDConversion(5)]
		[DispId(282)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x17001D97 RID: 7575
		// (get) Token: 0x06003B35 RID: 15157
		[DispId(292)]
		public virtual extern bool ProtectContents { [DispId(292)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D98 RID: 7576
		// (get) Token: 0x06003B36 RID: 15158
		[DispId(293)]
		public virtual extern bool ProtectDrawingObjects { [DispId(293)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D99 RID: 7577
		// (get) Token: 0x06003B37 RID: 15159
		[DispId(1159)]
		public virtual extern bool ProtectionMode { [LCIDConversion(0)] [DispId(1159)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003B38 RID: 15160
		[TypeLibFunc(1089)]
		[DispId(65559)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void _Dummy23();

		// Token: 0x06003B39 RID: 15161
		[LCIDConversion(9)]
		[TypeLibFunc(1088)]
		[DispId(284)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06003B3A RID: 15162
		[DispId(235)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003B3B RID: 15163
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17001D9A RID: 7578
		// (get) Token: 0x06003B3C RID: 15164
		// (set) Token: 0x06003B3D RID: 15165
		[DispId(558)]
		public virtual extern XlSheetVisibility Visible { [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D9B RID: 7579
		// (get) Token: 0x06003B3E RID: 15166
		[DispId(1377)]
		public virtual extern Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B3F RID: 15167
		[DispId(151)]
		[TypeLibFunc(1088)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x06003B40 RID: 15168
		[TypeLibFunc(64)]
		[DispId(760)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001D9C RID: 7580
		// (get) Token: 0x06003B41 RID: 15169
		[DispId(17)]
		public virtual extern ChartGroup Area3DGroup { [LCIDConversion(0)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B42 RID: 15170
		[LCIDConversion(1)]
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object AreaGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B43 RID: 15171
		[TypeLibFunc(64)]
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutoFormat([In] int Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17001D9D RID: 7581
		// (get) Token: 0x06003B44 RID: 15172
		// (set) Token: 0x06003B45 RID: 15173
		[DispId(107)]
		public virtual extern bool AutoScaling { [LCIDConversion(0)] [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B46 RID: 15174
		[DispId(23)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Axes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x06003B47 RID: 15175
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x17001D9E RID: 7582
		// (get) Token: 0x06003B48 RID: 15176
		[DispId(18)]
		public virtual extern ChartGroup Bar3DGroup { [LCIDConversion(0)] [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B49 RID: 15177
		[DispId(10)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object BarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B4A RID: 15178
		[LCIDConversion(1)]
		[DispId(557)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001D9F RID: 7583
		// (get) Token: 0x06003B4B RID: 15179
		[DispId(80)]
		public virtual extern ChartArea ChartArea { [LCIDConversion(0)] [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B4C RID: 15180
		[DispId(8)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ChartGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B4D RID: 15181
		[LCIDConversion(1)]
		[DispId(1060)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DA0 RID: 7584
		// (get) Token: 0x06003B4E RID: 15182
		[DispId(81)]
		public virtual extern ChartTitle ChartTitle { [DispId(81)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B4F RID: 15183
		[LCIDConversion(11)]
		[DispId(196)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChartWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLegend, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ValueTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraTitle);

		// Token: 0x06003B50 RID: 15184
		[LCIDConversion(1)]
		[DispId(824)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B51 RID: 15185
		[DispId(505)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x17001DA1 RID: 7585
		// (get) Token: 0x06003B52 RID: 15186
		[DispId(19)]
		public virtual extern ChartGroup Column3DGroup { [DispId(19)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B53 RID: 15187
		[LCIDConversion(1)]
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ColumnGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B54 RID: 15188
		[DispId(213)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture, [In] XlPictureAppearance Size = XlPictureAppearance.xlPrinter);

		// Token: 0x17001DA2 RID: 7586
		// (get) Token: 0x06003B55 RID: 15189
		[DispId(79)]
		public virtual extern Corners Corners { [DispId(79)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B56 RID: 15190
		[DispId(458)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance Size = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x17001DA3 RID: 7587
		// (get) Token: 0x06003B57 RID: 15191
		[DispId(1395)]
		public virtual extern DataTable DataTable { [DispId(1395)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA4 RID: 7588
		// (get) Token: 0x06003B58 RID: 15192
		// (set) Token: 0x06003B59 RID: 15193
		[DispId(48)]
		public virtual extern int DepthPercent { [LCIDConversion(0)] [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B5A RID: 15194
		[DispId(1120)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deselect();

		// Token: 0x17001DA5 RID: 7589
		// (get) Token: 0x06003B5B RID: 15195
		// (set) Token: 0x06003B5C RID: 15196
		[DispId(93)]
		public virtual extern XlDisplayBlanksAs DisplayBlanksAs { [LCIDConversion(0)] [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B5D RID: 15197
		[DispId(14)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DoughnutGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B5E RID: 15198
		[DispId(772)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B5F RID: 15199
		[TypeLibFunc(64)]
		[DispId(88)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B60 RID: 15200
		[DispId(836)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DA6 RID: 7590
		// (get) Token: 0x06003B61 RID: 15201
		// (set) Token: 0x06003B62 RID: 15202
		[DispId(49)]
		public virtual extern int Elevation { [DispId(49)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B63 RID: 15203
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06003B64 RID: 15204
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x17001DA7 RID: 7591
		// (get) Token: 0x06003B65 RID: 15205
		[DispId(83)]
		public virtual extern Floor Floor { [DispId(83)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA8 RID: 7592
		// (get) Token: 0x06003B66 RID: 15206
		// (set) Token: 0x06003B67 RID: 15207
		[DispId(50)]
		public virtual extern int GapDepth { [DispId(50)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B68 RID: 15208
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(834)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B69 RID: 15209
		[DispId(1113)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DA9 RID: 7593
		// (get) Token: 0x06003B6A RID: 15210
		// (set) Token: 0x06003B6B RID: 15211
		[DispId(52)]
		public virtual extern object HasAxis { [LCIDConversion(2)] [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(52)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001DAA RID: 7594
		// (get) Token: 0x06003B6C RID: 15212
		// (set) Token: 0x06003B6D RID: 15213
		[DispId(1396)]
		public virtual extern bool HasDataTable { [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DAB RID: 7595
		// (get) Token: 0x06003B6E RID: 15214
		// (set) Token: 0x06003B6F RID: 15215
		[DispId(53)]
		public virtual extern bool HasLegend { [DispId(53)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DAC RID: 7596
		// (get) Token: 0x06003B70 RID: 15216
		// (set) Token: 0x06003B71 RID: 15217
		[DispId(54)]
		public virtual extern bool HasTitle { [LCIDConversion(0)] [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(54)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DAD RID: 7597
		// (get) Token: 0x06003B72 RID: 15218
		// (set) Token: 0x06003B73 RID: 15219
		[DispId(55)]
		public virtual extern int HeightPercent { [LCIDConversion(0)] [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DAE RID: 7598
		// (get) Token: 0x06003B74 RID: 15220
		[DispId(1393)]
		public virtual extern Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B75 RID: 15221
		[DispId(841)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DAF RID: 7599
		// (get) Token: 0x06003B76 RID: 15222
		[DispId(84)]
		public virtual extern Legend Legend { [DispId(84)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DB0 RID: 7600
		// (get) Token: 0x06003B77 RID: 15223
		[DispId(20)]
		public virtual extern ChartGroup Line3DGroup { [LCIDConversion(0)] [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B78 RID: 15224
		[LCIDConversion(1)]
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object LineGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B79 RID: 15225
		[TypeLibFunc(64)]
		[DispId(767)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B7A RID: 15226
		[DispId(832)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B7B RID: 15227
		[DispId(1397)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Chart Location([In] XlChartLocation Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x06003B7C RID: 15228
		[LCIDConversion(1)]
		[DispId(799)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B7D RID: 15229
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B7E RID: 15230
		[LCIDConversion(1)]
		[DispId(801)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B7F RID: 15231
		[DispId(211)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17001DB1 RID: 7601
		// (get) Token: 0x06003B80 RID: 15232
		// (set) Token: 0x06003B81 RID: 15233
		[DispId(57)]
		public virtual extern int Perspective { [LCIDConversion(0)] [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B82 RID: 15234
		[TypeLibFunc(64)]
		[DispId(771)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DB2 RID: 7602
		// (get) Token: 0x06003B83 RID: 15235
		[DispId(21)]
		public virtual extern ChartGroup Pie3DGroup { [DispId(21)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B84 RID: 15236
		[DispId(13)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object PieGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DB3 RID: 7603
		// (get) Token: 0x06003B85 RID: 15237
		[DispId(85)]
		public virtual extern PlotArea PlotArea { [DispId(85)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DB4 RID: 7604
		// (get) Token: 0x06003B86 RID: 15238
		// (set) Token: 0x06003B87 RID: 15239
		[DispId(92)]
		public virtual extern bool PlotVisibleOnly { [LCIDConversion(0)] [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B88 RID: 15240
		[DispId(15)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object RadarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B89 RID: 15241
		[DispId(774)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DB5 RID: 7605
		// (get) Token: 0x06003B8A RID: 15242
		// (set) Token: 0x06003B8B RID: 15243
		[DispId(58)]
		public virtual extern object RightAngleAxes { [LCIDConversion(0)] [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(58)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001DB6 RID: 7606
		// (get) Token: 0x06003B8C RID: 15244
		// (set) Token: 0x06003B8D RID: 15245
		[DispId(59)]
		public virtual extern object Rotation { [DispId(59)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(59)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06003B8E RID: 15246
		[TypeLibFunc(64)]
		[DispId(830)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003B8F RID: 15247
		[DispId(68)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DB7 RID: 7607
		// (get) Token: 0x06003B90 RID: 15248
		// (set) Token: 0x06003B91 RID: 15249
		[DispId(94)]
		public virtual extern bool SizeWithWindow { [LCIDConversion(0)] [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DB8 RID: 7608
		// (get) Token: 0x06003B92 RID: 15250
		// (set) Token: 0x06003B93 RID: 15251
		[DispId(1399)]
		public virtual extern bool ShowWindow { [DispId(1399)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1399)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B94 RID: 15252
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(838)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DB9 RID: 7609
		// (get) Token: 0x06003B95 RID: 15253
		// (set) Token: 0x06003B96 RID: 15254
		[DispId(109)]
		public virtual extern int SubType { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(109)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DBA RID: 7610
		// (get) Token: 0x06003B97 RID: 15255
		[DispId(22)]
		public virtual extern ChartGroup SurfaceGroup { [LCIDConversion(0)] [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B98 RID: 15256
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(777)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DBB RID: 7611
		// (get) Token: 0x06003B99 RID: 15257
		// (set) Token: 0x06003B9A RID: 15258
		[DispId(108)]
		public virtual extern int Type { [LCIDConversion(0)] [DispId(108)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DBC RID: 7612
		// (get) Token: 0x06003B9B RID: 15259
		// (set) Token: 0x06003B9C RID: 15260
		[DispId(1400)]
		public virtual extern XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B9D RID: 15261
		[DispId(1401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyCustomType([In] XlChartType ChartType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TypeName);

		// Token: 0x17001DBD RID: 7613
		// (get) Token: 0x06003B9E RID: 15262
		[DispId(86)]
		public virtual extern Walls Walls { [LCIDConversion(0)] [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DBE RID: 7614
		// (get) Token: 0x06003B9F RID: 15263
		// (set) Token: 0x06003BA0 RID: 15264
		[DispId(210)]
		public virtual extern bool WallsAndGridlines2D { [LCIDConversion(0)] [DispId(210)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(210)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003BA1 RID: 15265
		[LCIDConversion(1)]
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object XYGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001DBF RID: 7615
		// (get) Token: 0x06003BA2 RID: 15266
		// (set) Token: 0x06003BA3 RID: 15267
		[DispId(1403)]
		public virtual extern XlBarShape BarShape { [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC0 RID: 7616
		// (get) Token: 0x06003BA4 RID: 15268
		// (set) Token: 0x06003BA5 RID: 15269
		[DispId(202)]
		public virtual extern XlRowCol PlotBy { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003BA6 RID: 15270
		[TypeLibFunc(64)]
		[DispId(1404)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyChartBuild();

		// Token: 0x17001DC1 RID: 7617
		// (get) Token: 0x06003BA7 RID: 15271
		// (set) Token: 0x06003BA8 RID: 15272
		[DispId(1405)]
		public virtual extern bool ProtectFormatting { [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC2 RID: 7618
		// (get) Token: 0x06003BA9 RID: 15273
		// (set) Token: 0x06003BAA RID: 15274
		[DispId(1406)]
		public virtual extern bool ProtectData { [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC3 RID: 7619
		// (get) Token: 0x06003BAB RID: 15275
		// (set) Token: 0x06003BAC RID: 15276
		[DispId(1407)]
		public virtual extern bool ProtectGoalSeek { [DispId(1407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC4 RID: 7620
		// (get) Token: 0x06003BAD RID: 15277
		// (set) Token: 0x06003BAE RID: 15278
		[DispId(1408)]
		public virtual extern bool ProtectSelection { [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003BAF RID: 15279
		[DispId(1409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetChartElement([In] int x, [In] int y, [In] ref int ElementID, [In] ref int Arg1, [In] ref int Arg2);

		// Token: 0x06003BB0 RID: 15280
		[DispId(1413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetSourceData([MarshalAs(UnmanagedType.Interface)] [In] Range Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy);

		// Token: 0x06003BB1 RID: 15281
		[DispId(1414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Export([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Interactive);

		// Token: 0x06003BB2 RID: 15282
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x17001DC5 RID: 7621
		// (get) Token: 0x06003BB3 RID: 15283
		[DispId(1814)]
		public virtual extern PivotLayout PivotLayout { [DispId(1814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC6 RID: 7622
		// (get) Token: 0x06003BB4 RID: 15284
		// (set) Token: 0x06003BB5 RID: 15285
		[DispId(1815)]
		public virtual extern bool HasPivotFields { [DispId(1815)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1815)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC7 RID: 7623
		// (get) Token: 0x06003BB6 RID: 15286
		[DispId(1816)]
		public virtual extern Scripts Scripts { [DispId(1816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003BB7 RID: 15287
		[LCIDConversion(8)]
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x17001DC8 RID: 7624
		// (get) Token: 0x06003BB8 RID: 15288
		[DispId(1041)]
		public virtual extern Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC9 RID: 7625
		// (get) Token: 0x06003BB9 RID: 15289
		[DispId(2021)]
		public virtual extern MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003BBA RID: 15290
		[DispId(1922)]
		[LCIDConversion(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x06003BBB RID: 15291
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x06003BBC RID: 15292
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06003BBD RID: 15293
		// (remove) Token: 0x06003BBE RID: 15294
		public virtual extern event ChartEvents_ActivateEventHandler ChartEvents_Event_Activate;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06003BBF RID: 15295
		// (remove) Token: 0x06003BC0 RID: 15296
		public virtual extern event ChartEvents_DeactivateEventHandler Deactivate;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06003BC1 RID: 15297
		// (remove) Token: 0x06003BC2 RID: 15298
		public virtual extern event ChartEvents_ResizeEventHandler Resize;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06003BC3 RID: 15299
		// (remove) Token: 0x06003BC4 RID: 15300
		public virtual extern event ChartEvents_MouseDownEventHandler MouseDown;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06003BC5 RID: 15301
		// (remove) Token: 0x06003BC6 RID: 15302
		public virtual extern event ChartEvents_MouseUpEventHandler MouseUp;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06003BC7 RID: 15303
		// (remove) Token: 0x06003BC8 RID: 15304
		public virtual extern event ChartEvents_MouseMoveEventHandler MouseMove;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06003BC9 RID: 15305
		// (remove) Token: 0x06003BCA RID: 15306
		public virtual extern event ChartEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06003BCB RID: 15307
		// (remove) Token: 0x06003BCC RID: 15308
		public virtual extern event ChartEvents_DragPlotEventHandler DragPlot;

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06003BCD RID: 15309
		// (remove) Token: 0x06003BCE RID: 15310
		public virtual extern event ChartEvents_DragOverEventHandler DragOver;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06003BCF RID: 15311
		// (remove) Token: 0x06003BD0 RID: 15312
		public virtual extern event ChartEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06003BD1 RID: 15313
		// (remove) Token: 0x06003BD2 RID: 15314
		public virtual extern event ChartEvents_SelectEventHandler ChartEvents_Event_Select;

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06003BD3 RID: 15315
		// (remove) Token: 0x06003BD4 RID: 15316
		public virtual extern event ChartEvents_SeriesChangeEventHandler SeriesChange;

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06003BD5 RID: 15317
		// (remove) Token: 0x06003BD6 RID: 15318
		public virtual extern event ChartEvents_CalculateEventHandler Calculate;
	}
}
