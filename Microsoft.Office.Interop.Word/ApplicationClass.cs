using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200017F RID: 383
	[ComSourceInterfaces("Microsoft.Office.Interop.Word.ApplicationEvents4\0Microsoft.Office.Interop.Word.ApplicationEvents\0Microsoft.Office.Interop.Word.ApplicationEvents2\0Microsoft.Office.Interop.Word.ApplicationEvents3\0\0")]
	[Guid("000209FF-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[DefaultMember("Name")]
	[ClassInterface(0)]
	[ComImport]
	public class ApplicationClass : _Application, Application, ApplicationEvents4_Event, ApplicationEvents_Event, ApplicationEvents2_Event, ApplicationEvents3_Event
	{
		// Token: 0x060013B4 RID: 5044
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ApplicationClass();

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x060013B5 RID: 5045
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x060013B6 RID: 5046
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x060013B7 RID: 5047
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x060013B8 RID: 5048
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x060013B9 RID: 5049
		[DispId(6)]
		public virtual extern Documents Documents { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x060013BA RID: 5050
		[DispId(2)]
		public virtual extern Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x060013BB RID: 5051
		[DispId(3)]
		public virtual extern Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060013BC RID: 5052
		[DispId(4)]
		public virtual extern Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060013BD RID: 5053
		[DispId(5)]
		public virtual extern Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x060013BE RID: 5054
		[DispId(1)]
		public virtual extern object WordBasic { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x060013BF RID: 5055
		[DispId(7)]
		public virtual extern RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x060013C0 RID: 5056
		[DispId(8)]
		public virtual extern Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x060013C1 RID: 5057
		[DispId(9)]
		public virtual extern System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x060013C2 RID: 5058
		[DispId(10)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x060013C3 RID: 5059
		[DispId(11)]
		public virtual extern FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x060013C4 RID: 5060
		[DispId(12)]
		public virtual extern FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x060013C5 RID: 5061
		[DispId(13)]
		public virtual extern FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x060013C6 RID: 5062
		[DispId(14)]
		public virtual extern Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x060013C7 RID: 5063
		[DispId(15)]
		public virtual extern Assistant Assistant { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x060013C8 RID: 5064
		[DispId(16)]
		public virtual extern Browser Browser { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x060013C9 RID: 5065
		[DispId(17)]
		public virtual extern FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x060013CA RID: 5066
		[DispId(18)]
		public virtual extern MailingLabel MailingLabel { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x060013CB RID: 5067
		[DispId(19)]
		public virtual extern Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x060013CC RID: 5068
		[DispId(20)]
		public virtual extern CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x060013CD RID: 5069
		[DispId(21)]
		public virtual extern AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x060013CE RID: 5070
		[DispId(22)]
		public virtual extern AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x060013CF RID: 5071
		// (set) Token: 0x060013D0 RID: 5072
		[DispId(23)]
		public virtual extern bool Visible { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x060013D1 RID: 5073
		[DispId(24)]
		public virtual extern string Version { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060013D2 RID: 5074
		// (set) Token: 0x060013D3 RID: 5075
		[DispId(26)]
		public virtual extern bool ScreenUpdating { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060013D4 RID: 5076
		// (set) Token: 0x060013D5 RID: 5077
		[DispId(27)]
		public virtual extern bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060013D6 RID: 5078
		[DispId(28)]
		public virtual extern Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060013D7 RID: 5079
		// (set) Token: 0x060013D8 RID: 5080
		[DispId(29)]
		public virtual extern bool DisplayStatusBar { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060013D9 RID: 5081
		[DispId(30)]
		public virtual extern bool SpecialMode { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060013DA RID: 5082
		[DispId(33)]
		public virtual extern int UsableWidth { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060013DB RID: 5083
		[DispId(34)]
		public virtual extern int UsableHeight { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060013DC RID: 5084
		[DispId(36)]
		public virtual extern bool MathCoprocessorAvailable { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060013DD RID: 5085
		[DispId(37)]
		public virtual extern bool MouseAvailable { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060013DE RID: 5086
		[DispId(46)]
		public virtual extern object International { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060013DF RID: 5087
		[DispId(47)]
		public virtual extern string Build { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060013E0 RID: 5088
		[DispId(48)]
		public virtual extern bool CapsLock { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060013E1 RID: 5089
		[DispId(49)]
		public virtual extern bool NumLock { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060013E2 RID: 5090
		// (set) Token: 0x060013E3 RID: 5091
		[DispId(52)]
		public virtual extern string UserName { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060013E4 RID: 5092
		// (set) Token: 0x060013E5 RID: 5093
		[DispId(53)]
		public virtual extern string UserInitials { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060013E6 RID: 5094
		// (set) Token: 0x060013E7 RID: 5095
		[DispId(54)]
		public virtual extern string UserAddress { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060013E8 RID: 5096
		[DispId(55)]
		public virtual extern object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060013E9 RID: 5097
		// (set) Token: 0x060013EA RID: 5098
		[DispId(56)]
		public virtual extern bool DisplayRecentFiles { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060013EB RID: 5099
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060013EC RID: 5100
		[DispId(59)]
		public virtual extern SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060013ED RID: 5101
		[DispId(61)]
		public virtual extern VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060013EE RID: 5102
		// (set) Token: 0x060013EF RID: 5103
		[DispId(64)]
		public virtual extern string DefaultSaveFormat { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060013F0 RID: 5104
		[DispId(65)]
		public virtual extern ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x060013F1 RID: 5105
		// (set) Token: 0x060013F2 RID: 5106
		[DispId(66)]
		public virtual extern string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x060013F3 RID: 5107
		[DispId(67)]
		public virtual extern Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x060013F4 RID: 5108
		// (set) Token: 0x060013F5 RID: 5109
		[DispId(68)]
		public virtual extern object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x060013F6 RID: 5110
		[DispId(69)]
		public virtual extern KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x060013F7 RID: 5111
		[DispId(70)]
		public virtual extern KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x060013F8 RID: 5112
		[DispId(71)]
		public virtual extern KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x060013F9 RID: 5113
		// (set) Token: 0x060013FA RID: 5114
		[DispId(80)]
		public virtual extern string Caption { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x060013FB RID: 5115
		[DispId(81)]
		public virtual extern string Path { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x060013FC RID: 5116
		// (set) Token: 0x060013FD RID: 5117
		[DispId(82)]
		public virtual extern bool DisplayScrollBars { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060013FE RID: 5118
		// (set) Token: 0x060013FF RID: 5119
		[DispId(83)]
		public virtual extern string StartupPath { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001400 RID: 5120
		[DispId(85)]
		public virtual extern int BackgroundSavingStatus { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001401 RID: 5121
		[DispId(86)]
		public virtual extern int BackgroundPrintingStatus { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001402 RID: 5122
		// (set) Token: 0x06001403 RID: 5123
		[DispId(87)]
		public virtual extern int Left { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001404 RID: 5124
		// (set) Token: 0x06001405 RID: 5125
		[DispId(88)]
		public virtual extern int Top { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001406 RID: 5126
		// (set) Token: 0x06001407 RID: 5127
		[DispId(89)]
		public virtual extern int Width { [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06001408 RID: 5128
		// (set) Token: 0x06001409 RID: 5129
		[DispId(90)]
		public virtual extern int Height { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600140A RID: 5130
		// (set) Token: 0x0600140B RID: 5131
		[DispId(91)]
		public virtual extern WdWindowState WindowState { [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x0600140C RID: 5132
		// (set) Token: 0x0600140D RID: 5133
		[DispId(92)]
		public virtual extern bool DisplayAutoCompleteTips { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x0600140E RID: 5134
		[DispId(93)]
		public virtual extern Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x0600140F RID: 5135
		// (set) Token: 0x06001410 RID: 5136
		[DispId(94)]
		public virtual extern WdAlertLevel DisplayAlerts { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06001411 RID: 5137
		[DispId(95)]
		public virtual extern Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001412 RID: 5138
		[DispId(96)]
		public virtual extern string PathSeparator { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B19 RID: 2841
		// (set) Token: 0x06001413 RID: 5139
		[DispId(97)]
		public virtual extern string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001414 RID: 5140
		[DispId(98)]
		public virtual extern bool MAPIAvailable { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001415 RID: 5141
		// (set) Token: 0x06001416 RID: 5142
		[DispId(99)]
		public virtual extern bool DisplayScreenTips { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06001417 RID: 5143
		// (set) Token: 0x06001418 RID: 5144
		[DispId(100)]
		public virtual extern WdEnableCancelKey EnableCancelKey { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06001419 RID: 5145
		[DispId(101)]
		public virtual extern bool UserControl { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x0600141A RID: 5146
		[DispId(103)]
		public virtual extern FileSearch FileSearch { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x0600141B RID: 5147
		[DispId(104)]
		public virtual extern WdMailSystem MailSystem { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x0600141C RID: 5148
		// (set) Token: 0x0600141D RID: 5149
		[DispId(105)]
		public virtual extern string DefaultTableSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600141E RID: 5150
		// (set) Token: 0x0600141F RID: 5151
		[DispId(106)]
		public virtual extern bool ShowVisualBasicEditor { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06001420 RID: 5152
		// (set) Token: 0x06001421 RID: 5153
		[DispId(108)]
		public virtual extern string BrowseExtraFileTypes { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06001422 RID: 5154
		[DispId(109)]
		public virtual extern bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06001423 RID: 5155
		[DispId(110)]
		public virtual extern HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001424 RID: 5156
		[DispId(348)]
		public virtual extern MailMessage MailMessage { [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06001425 RID: 5157
		[DispId(386)]
		public virtual extern bool FocusInMailHeader { [DispId(386)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001426 RID: 5158
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Quit([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x06001427 RID: 5159
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ScreenRefresh();

		// Token: 0x06001428 RID: 5160
		[DispId(302)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x06001429 RID: 5161
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void LookupNameProperties([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x0600142A RID: 5162
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SubstituteFont([MarshalAs(UnmanagedType.BStr)] [In] string UnavailableFont, [MarshalAs(UnmanagedType.BStr)] [In] string SubstituteFont);

		// Token: 0x0600142B RID: 5163
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x0600142C RID: 5164
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x0600142D RID: 5165
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x0600142E RID: 5166
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x0600142F RID: 5167
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x06001430 RID: 5168
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x06001431 RID: 5169
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminateAll();

		// Token: 0x06001432 RID: 5170
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x06001433 RID: 5171
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x06001434 RID: 5172
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerCopy([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Destination, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x06001435 RID: 5173
		[DispId(319)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerDelete([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x06001436 RID: 5174
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerRename([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] WdOrganizerObject Object);

		// Token: 0x06001437 RID: 5175
		[DispId(321)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddAddress([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array TagID, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array Value);

		// Token: 0x06001438 RID: 5176
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetAddress([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplaySelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CheckNamesDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecentAddressesChoice, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateRecentAddresses);

		// Token: 0x06001439 RID: 5177
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckGrammar([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600143A RID: 5178
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x0600143B RID: 5179
		[DispId(326)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetIgnoreAll();

		// Token: 0x0600143C RID: 5180
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x0600143D RID: 5181
		[DispId(328)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GoBack();

		// Token: 0x0600143E RID: 5182
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x0600143F RID: 5183
		[DispId(330)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutomaticChange();

		// Token: 0x06001440 RID: 5184
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowMe();

		// Token: 0x06001441 RID: 5185
		[DispId(332)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void HelpTool();

		// Token: 0x06001442 RID: 5186
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x06001443 RID: 5187
		[DispId(346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ListCommands([In] bool ListAllCommands);

		// Token: 0x06001444 RID: 5188
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowClipboard();

		// Token: 0x06001445 RID: 5189
		[DispId(350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnTime([MarshalAs(UnmanagedType.Struct)] [In] ref object When, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Tolerance);

		// Token: 0x06001446 RID: 5190
		[DispId(351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void NextLetter();

		// Token: 0x06001447 RID: 5191
		[DispId(353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern short MountVolume([MarshalAs(UnmanagedType.BStr)] [In] string Zone, [MarshalAs(UnmanagedType.BStr)] [In] string Server, [MarshalAs(UnmanagedType.BStr)] [In] string Volume, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object User, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UserPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VolumePassword);

		// Token: 0x06001448 RID: 5192
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06001449 RID: 5193
		[DispId(356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFax();

		// Token: 0x0600144A RID: 5194
		[DispId(357)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x0600144B RID: 5195
		[TypeLibFunc(64)]
		[DispId(358)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunOld([MarshalAs(UnmanagedType.BStr)] [In] string MacroName);

		// Token: 0x0600144C RID: 5196
		[DispId(359)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GoForward();

		// Token: 0x0600144D RID: 5197
		[DispId(360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Move([In] int Left, [In] int Top);

		// Token: 0x0600144E RID: 5198
		[DispId(361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Resize([In] int Width, [In] int Height);

		// Token: 0x0600144F RID: 5199
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float InchesToPoints([In] float Inches);

		// Token: 0x06001450 RID: 5200
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float CentimetersToPoints([In] float Centimeters);

		// Token: 0x06001451 RID: 5201
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float MillimetersToPoints([In] float Millimeters);

		// Token: 0x06001452 RID: 5202
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PicasToPoints([In] float Picas);

		// Token: 0x06001453 RID: 5203
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float LinesToPoints([In] float Lines);

		// Token: 0x06001454 RID: 5204
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToInches([In] float Points);

		// Token: 0x06001455 RID: 5205
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToCentimeters([In] float Points);

		// Token: 0x06001456 RID: 5206
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToMillimeters([In] float Points);

		// Token: 0x06001457 RID: 5207
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPicas([In] float Points);

		// Token: 0x06001458 RID: 5208
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToLines([In] float Points);

		// Token: 0x06001459 RID: 5209
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x0600145A RID: 5210
		[DispId(387)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x0600145B RID: 5211
		[DispId(388)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x0600145C RID: 5212
		[DispId(400)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KeyboardLatin();

		// Token: 0x0600145D RID: 5213
		[DispId(401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KeyboardBidi();

		// Token: 0x0600145E RID: 5214
		[DispId(402)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleKeyboard();

		// Token: 0x0600145F RID: 5215
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int Keyboard([In] int LangId = 0);

		// Token: 0x06001460 RID: 5216
		[DispId(404)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ProductCode();

		// Token: 0x06001461 RID: 5217
		[DispId(405)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern DefaultWebOptions DefaultWebOptions();

		// Token: 0x06001462 RID: 5218
		[TypeLibFunc(64)]
		[DispId(407)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DiscussionSupport([MarshalAs(UnmanagedType.Struct)] [In] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] ref object cid, [MarshalAs(UnmanagedType.Struct)] [In] ref object piCSE);

		// Token: 0x06001463 RID: 5219
		[DispId(414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdDocumentMedium DocumentType);

		// Token: 0x06001464 RID: 5220
		[DispId(416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetDefaultTheme([In] WdDocumentMedium DocumentType);

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06001465 RID: 5221
		[DispId(389)]
		public virtual extern EmailOptions EmailOptions { [DispId(389)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001466 RID: 5222
		[DispId(391)]
		public virtual extern MsoLanguageID Language { [DispId(391)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001467 RID: 5223
		[DispId(111)]
		public virtual extern COMAddIns COMAddIns { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001468 RID: 5224
		// (set) Token: 0x06001469 RID: 5225
		[DispId(112)]
		public virtual extern bool CheckLanguage { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x0600146A RID: 5226
		[DispId(403)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x0600146B RID: 5227
		[DispId(406)]
		public virtual extern bool Dummy1 { [TypeLibFunc(64)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x0600146C RID: 5228
		[DispId(409)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x0600146D RID: 5229
		// (set) Token: 0x0600146E RID: 5230
		[DispId(447)]
		public virtual extern MsoFeatureInstall FeatureInstall { [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600146F RID: 5231
		[TypeLibFunc(64)]
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x06001470 RID: 5232
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Run([MarshalAs(UnmanagedType.BStr)] [In] string MacroName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg30);

		// Token: 0x06001471 RID: 5233
		[DispId(448)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001472 RID: 5234
		// (set) Token: 0x06001473 RID: 5235
		[DispId(449)]
		public virtual extern MsoAutomationSecurity AutomationSecurity { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06001474 RID: 5236
		[DispId(450)]
		public virtual extern FileDialog FileDialog { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06001475 RID: 5237
		// (set) Token: 0x06001476 RID: 5238
		[DispId(451)]
		public virtual extern string EmailTemplate { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06001477 RID: 5239
		// (set) Token: 0x06001478 RID: 5240
		[DispId(452)]
		public virtual extern bool ShowWindowsInTaskbar { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06001479 RID: 5241
		[DispId(454)]
		public virtual extern NewFile NewDocument { [DispId(454)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x0600147A RID: 5242
		// (set) Token: 0x0600147B RID: 5243
		[DispId(455)]
		public virtual extern bool ShowStartupDialog { [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600147C RID: 5244
		[DispId(456)]
		public virtual extern AutoCorrect AutoCorrectEmail { [DispId(456)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x0600147D RID: 5245
		[DispId(457)]
		public virtual extern TaskPanes TaskPanes { [DispId(457)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x0600147E RID: 5246
		// (set) Token: 0x0600147F RID: 5247
		[DispId(459)]
		public virtual extern bool DefaultLegalBlackline { [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001480 RID: 5248
		[TypeLibFunc(64)]
		[DispId(458)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Dummy2();

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06001481 RID: 5249
		[DispId(460)]
		public virtual extern SmartTagRecognizers SmartTagRecognizers { [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06001482 RID: 5250
		[DispId(461)]
		public virtual extern SmartTagTypes SmartTagTypes { [DispId(461)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06001483 RID: 5251
		[DispId(463)]
		public virtual extern XMLNamespaces XMLNamespaces { [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001484 RID: 5252
		[DispId(464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PutFocusInMailHeader();

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001485 RID: 5253
		[DispId(465)]
		public virtual extern bool ArbitraryXMLSupportAvailable { [DispId(465)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06001486 RID: 5254
		// (remove) Token: 0x06001487 RID: 5255
		public virtual extern event ApplicationEvents4_StartupEventHandler Startup;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06001488 RID: 5256
		// (remove) Token: 0x06001489 RID: 5257
		public virtual extern event ApplicationEvents4_QuitEventHandler ApplicationEvents4_Event_Quit;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600148A RID: 5258
		// (remove) Token: 0x0600148B RID: 5259
		public virtual extern event ApplicationEvents4_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600148C RID: 5260
		// (remove) Token: 0x0600148D RID: 5261
		public virtual extern event ApplicationEvents4_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600148E RID: 5262
		// (remove) Token: 0x0600148F RID: 5263
		public virtual extern event ApplicationEvents4_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06001490 RID: 5264
		// (remove) Token: 0x06001491 RID: 5265
		public virtual extern event ApplicationEvents4_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001492 RID: 5266
		// (remove) Token: 0x06001493 RID: 5267
		public virtual extern event ApplicationEvents4_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06001494 RID: 5268
		// (remove) Token: 0x06001495 RID: 5269
		public virtual extern event ApplicationEvents4_NewDocumentEventHandler ApplicationEvents4_Event_NewDocument;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06001496 RID: 5270
		// (remove) Token: 0x06001497 RID: 5271
		public virtual extern event ApplicationEvents4_WindowActivateEventHandler WindowActivate;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06001498 RID: 5272
		// (remove) Token: 0x06001499 RID: 5273
		public virtual extern event ApplicationEvents4_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600149A RID: 5274
		// (remove) Token: 0x0600149B RID: 5275
		public virtual extern event ApplicationEvents4_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600149C RID: 5276
		// (remove) Token: 0x0600149D RID: 5277
		public virtual extern event ApplicationEvents4_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600149E RID: 5278
		// (remove) Token: 0x0600149F RID: 5279
		public virtual extern event ApplicationEvents4_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060014A0 RID: 5280
		// (remove) Token: 0x060014A1 RID: 5281
		public virtual extern event ApplicationEvents4_EPostagePropertyDialogEventHandler EPostagePropertyDialog;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060014A2 RID: 5282
		// (remove) Token: 0x060014A3 RID: 5283
		public virtual extern event ApplicationEvents4_EPostageInsertEventHandler EPostageInsert;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060014A4 RID: 5284
		// (remove) Token: 0x060014A5 RID: 5285
		public virtual extern event ApplicationEvents4_MailMergeAfterMergeEventHandler MailMergeAfterMerge;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060014A6 RID: 5286
		// (remove) Token: 0x060014A7 RID: 5287
		public virtual extern event ApplicationEvents4_MailMergeAfterRecordMergeEventHandler MailMergeAfterRecordMerge;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060014A8 RID: 5288
		// (remove) Token: 0x060014A9 RID: 5289
		public virtual extern event ApplicationEvents4_MailMergeBeforeMergeEventHandler MailMergeBeforeMerge;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060014AA RID: 5290
		// (remove) Token: 0x060014AB RID: 5291
		public virtual extern event ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler MailMergeBeforeRecordMerge;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060014AC RID: 5292
		// (remove) Token: 0x060014AD RID: 5293
		public virtual extern event ApplicationEvents4_MailMergeDataSourceLoadEventHandler MailMergeDataSourceLoad;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060014AE RID: 5294
		// (remove) Token: 0x060014AF RID: 5295
		public virtual extern event ApplicationEvents4_MailMergeDataSourceValidateEventHandler MailMergeDataSourceValidate;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060014B0 RID: 5296
		// (remove) Token: 0x060014B1 RID: 5297
		public virtual extern event ApplicationEvents4_MailMergeWizardSendToCustomEventHandler MailMergeWizardSendToCustom;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060014B2 RID: 5298
		// (remove) Token: 0x060014B3 RID: 5299
		public virtual extern event ApplicationEvents4_MailMergeWizardStateChangeEventHandler MailMergeWizardStateChange;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060014B4 RID: 5300
		// (remove) Token: 0x060014B5 RID: 5301
		public virtual extern event ApplicationEvents4_WindowSizeEventHandler WindowSize;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060014B6 RID: 5302
		// (remove) Token: 0x060014B7 RID: 5303
		public virtual extern event ApplicationEvents4_XMLSelectionChangeEventHandler XMLSelectionChange;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060014B8 RID: 5304
		// (remove) Token: 0x060014B9 RID: 5305
		public virtual extern event ApplicationEvents4_XMLValidationErrorEventHandler XMLValidationError;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060014BA RID: 5306
		// (remove) Token: 0x060014BB RID: 5307
		public virtual extern event ApplicationEvents4_DocumentSyncEventHandler DocumentSync;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060014BC RID: 5308
		// (remove) Token: 0x060014BD RID: 5309
		public virtual extern event ApplicationEvents4_EPostageInsertExEventHandler EPostageInsertEx;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060014BE RID: 5310
		// (remove) Token: 0x060014BF RID: 5311
		public virtual extern event ApplicationEvents2_StartupEventHandler ApplicationEvents2_Event_Startup;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060014C0 RID: 5312
		// (remove) Token: 0x060014C1 RID: 5313
		public virtual extern event ApplicationEvents2_QuitEventHandler ApplicationEvents2_Event_Quit;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060014C2 RID: 5314
		// (remove) Token: 0x060014C3 RID: 5315
		public virtual extern event ApplicationEvents2_DocumentChangeEventHandler ApplicationEvents2_Event_DocumentChange;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060014C4 RID: 5316
		// (remove) Token: 0x060014C5 RID: 5317
		public virtual extern event ApplicationEvents2_DocumentOpenEventHandler ApplicationEvents2_Event_DocumentOpen;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060014C6 RID: 5318
		// (remove) Token: 0x060014C7 RID: 5319
		public virtual extern event ApplicationEvents2_DocumentBeforeCloseEventHandler ApplicationEvents2_Event_DocumentBeforeClose;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060014C8 RID: 5320
		// (remove) Token: 0x060014C9 RID: 5321
		public virtual extern event ApplicationEvents2_DocumentBeforePrintEventHandler ApplicationEvents2_Event_DocumentBeforePrint;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060014CA RID: 5322
		// (remove) Token: 0x060014CB RID: 5323
		public virtual extern event ApplicationEvents2_DocumentBeforeSaveEventHandler ApplicationEvents2_Event_DocumentBeforeSave;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060014CC RID: 5324
		// (remove) Token: 0x060014CD RID: 5325
		public virtual extern event ApplicationEvents2_NewDocumentEventHandler ApplicationEvents2_Event_NewDocument;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060014CE RID: 5326
		// (remove) Token: 0x060014CF RID: 5327
		public virtual extern event ApplicationEvents2_WindowActivateEventHandler ApplicationEvents2_Event_WindowActivate;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060014D0 RID: 5328
		// (remove) Token: 0x060014D1 RID: 5329
		public virtual extern event ApplicationEvents2_WindowDeactivateEventHandler ApplicationEvents2_Event_WindowDeactivate;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060014D2 RID: 5330
		// (remove) Token: 0x060014D3 RID: 5331
		public virtual extern event ApplicationEvents2_WindowSelectionChangeEventHandler ApplicationEvents2_Event_WindowSelectionChange;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060014D4 RID: 5332
		// (remove) Token: 0x060014D5 RID: 5333
		public virtual extern event ApplicationEvents2_WindowBeforeRightClickEventHandler ApplicationEvents2_Event_WindowBeforeRightClick;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060014D6 RID: 5334
		// (remove) Token: 0x060014D7 RID: 5335
		public virtual extern event ApplicationEvents2_WindowBeforeDoubleClickEventHandler ApplicationEvents2_Event_WindowBeforeDoubleClick;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060014D8 RID: 5336
		// (remove) Token: 0x060014D9 RID: 5337
		public virtual extern event ApplicationEvents3_StartupEventHandler ApplicationEvents3_Event_Startup;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060014DA RID: 5338
		// (remove) Token: 0x060014DB RID: 5339
		public virtual extern event ApplicationEvents3_QuitEventHandler ApplicationEvents3_Event_Quit;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060014DC RID: 5340
		// (remove) Token: 0x060014DD RID: 5341
		public virtual extern event ApplicationEvents3_DocumentChangeEventHandler ApplicationEvents3_Event_DocumentChange;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060014DE RID: 5342
		// (remove) Token: 0x060014DF RID: 5343
		public virtual extern event ApplicationEvents3_DocumentOpenEventHandler ApplicationEvents3_Event_DocumentOpen;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060014E0 RID: 5344
		// (remove) Token: 0x060014E1 RID: 5345
		public virtual extern event ApplicationEvents3_DocumentBeforeCloseEventHandler ApplicationEvents3_Event_DocumentBeforeClose;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060014E2 RID: 5346
		// (remove) Token: 0x060014E3 RID: 5347
		public virtual extern event ApplicationEvents3_DocumentBeforePrintEventHandler ApplicationEvents3_Event_DocumentBeforePrint;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060014E4 RID: 5348
		// (remove) Token: 0x060014E5 RID: 5349
		public virtual extern event ApplicationEvents3_DocumentBeforeSaveEventHandler ApplicationEvents3_Event_DocumentBeforeSave;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060014E6 RID: 5350
		// (remove) Token: 0x060014E7 RID: 5351
		public virtual extern event ApplicationEvents3_NewDocumentEventHandler ApplicationEvents3_Event_NewDocument;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060014E8 RID: 5352
		// (remove) Token: 0x060014E9 RID: 5353
		public virtual extern event ApplicationEvents3_WindowActivateEventHandler ApplicationEvents3_Event_WindowActivate;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060014EA RID: 5354
		// (remove) Token: 0x060014EB RID: 5355
		public virtual extern event ApplicationEvents3_WindowDeactivateEventHandler ApplicationEvents3_Event_WindowDeactivate;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060014EC RID: 5356
		// (remove) Token: 0x060014ED RID: 5357
		public virtual extern event ApplicationEvents3_WindowSelectionChangeEventHandler ApplicationEvents3_Event_WindowSelectionChange;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060014EE RID: 5358
		// (remove) Token: 0x060014EF RID: 5359
		public virtual extern event ApplicationEvents3_WindowBeforeRightClickEventHandler ApplicationEvents3_Event_WindowBeforeRightClick;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060014F0 RID: 5360
		// (remove) Token: 0x060014F1 RID: 5361
		public virtual extern event ApplicationEvents3_WindowBeforeDoubleClickEventHandler ApplicationEvents3_Event_WindowBeforeDoubleClick;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060014F2 RID: 5362
		// (remove) Token: 0x060014F3 RID: 5363
		public virtual extern event ApplicationEvents3_EPostagePropertyDialogEventHandler ApplicationEvents3_Event_EPostagePropertyDialog;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060014F4 RID: 5364
		// (remove) Token: 0x060014F5 RID: 5365
		public virtual extern event ApplicationEvents3_EPostageInsertEventHandler ApplicationEvents3_Event_EPostageInsert;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060014F6 RID: 5366
		// (remove) Token: 0x060014F7 RID: 5367
		public virtual extern event ApplicationEvents3_MailMergeAfterMergeEventHandler ApplicationEvents3_Event_MailMergeAfterMerge;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060014F8 RID: 5368
		// (remove) Token: 0x060014F9 RID: 5369
		public virtual extern event ApplicationEvents3_MailMergeAfterRecordMergeEventHandler ApplicationEvents3_Event_MailMergeAfterRecordMerge;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060014FA RID: 5370
		// (remove) Token: 0x060014FB RID: 5371
		public virtual extern event ApplicationEvents3_MailMergeBeforeMergeEventHandler ApplicationEvents3_Event_MailMergeBeforeMerge;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060014FC RID: 5372
		// (remove) Token: 0x060014FD RID: 5373
		public virtual extern event ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler ApplicationEvents3_Event_MailMergeBeforeRecordMerge;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060014FE RID: 5374
		// (remove) Token: 0x060014FF RID: 5375
		public virtual extern event ApplicationEvents3_MailMergeDataSourceLoadEventHandler ApplicationEvents3_Event_MailMergeDataSourceLoad;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06001500 RID: 5376
		// (remove) Token: 0x06001501 RID: 5377
		public virtual extern event ApplicationEvents3_MailMergeDataSourceValidateEventHandler ApplicationEvents3_Event_MailMergeDataSourceValidate;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06001502 RID: 5378
		// (remove) Token: 0x06001503 RID: 5379
		public virtual extern event ApplicationEvents3_MailMergeWizardSendToCustomEventHandler ApplicationEvents3_Event_MailMergeWizardSendToCustom;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06001504 RID: 5380
		// (remove) Token: 0x06001505 RID: 5381
		public virtual extern event ApplicationEvents3_MailMergeWizardStateChangeEventHandler ApplicationEvents3_Event_MailMergeWizardStateChange;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06001506 RID: 5382
		// (remove) Token: 0x06001507 RID: 5383
		public virtual extern event ApplicationEvents3_WindowSizeEventHandler ApplicationEvents3_Event_WindowSize;
	}
}
