using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200017D RID: 381
	[Guid("000209F0-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[TypeLibType(11)]
	[ComImport]
	public class GlobalClass : _Global, Global
	{
		// Token: 0x06001366 RID: 4966
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern GlobalClass();

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001367 RID: 4967
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001368 RID: 4968
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06001369 RID: 4969
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600136A RID: 4970
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x0600136B RID: 4971
		[DispId(1)]
		public virtual extern Documents Documents { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x0600136C RID: 4972
		[DispId(2)]
		public virtual extern Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x0600136D RID: 4973
		[DispId(3)]
		public virtual extern Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x0600136E RID: 4974
		[DispId(4)]
		public virtual extern Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x0600136F RID: 4975
		[DispId(5)]
		public virtual extern Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001370 RID: 4976
		[DispId(6)]
		public virtual extern object WordBasic { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001371 RID: 4977
		// (set) Token: 0x06001372 RID: 4978
		[DispId(27)]
		public virtual extern bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001373 RID: 4979
		[DispId(7)]
		public virtual extern RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001374 RID: 4980
		[DispId(8)]
		public virtual extern Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001375 RID: 4981
		[DispId(9)]
		public virtual extern System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06001376 RID: 4982
		[DispId(10)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06001377 RID: 4983
		[DispId(11)]
		public virtual extern FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06001378 RID: 4984
		[DispId(12)]
		public virtual extern FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06001379 RID: 4985
		[DispId(13)]
		public virtual extern FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x0600137A RID: 4986
		[DispId(14)]
		public virtual extern Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x0600137B RID: 4987
		[DispId(15)]
		public virtual extern Assistant Assistant { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x0600137C RID: 4988
		[DispId(17)]
		public virtual extern FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x0600137D RID: 4989
		[DispId(19)]
		public virtual extern Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x0600137E RID: 4990
		[DispId(20)]
		public virtual extern CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x0600137F RID: 4991
		[DispId(21)]
		public virtual extern AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06001380 RID: 4992
		[DispId(22)]
		public virtual extern AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06001381 RID: 4993
		[DispId(28)]
		public virtual extern Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06001382 RID: 4994
		[DispId(55)]
		public virtual extern object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06001383 RID: 4995
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06001384 RID: 4996
		[DispId(59)]
		public virtual extern SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06001385 RID: 4997
		[DispId(61)]
		public virtual extern VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06001386 RID: 4998
		[DispId(65)]
		public virtual extern ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06001387 RID: 4999
		// (set) Token: 0x06001388 RID: 5000
		[DispId(66)]
		public virtual extern string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06001389 RID: 5001
		[DispId(67)]
		public virtual extern Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x0600138A RID: 5002
		// (set) Token: 0x0600138B RID: 5003
		[DispId(68)]
		public virtual extern object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x0600138C RID: 5004
		[DispId(69)]
		public virtual extern KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x0600138D RID: 5005
		[DispId(70)]
		public virtual extern KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x0600138E RID: 5006
		[DispId(71)]
		public virtual extern KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x0600138F RID: 5007
		[DispId(93)]
		public virtual extern Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001390 RID: 5008
		[DispId(95)]
		public virtual extern Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC9 RID: 2761
		// (set) Token: 0x06001391 RID: 5009
		[DispId(97)]
		public virtual extern string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001392 RID: 5010
		// (set) Token: 0x06001393 RID: 5011
		[DispId(104)]
		public virtual extern bool ShowVisualBasicEditor { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06001394 RID: 5012
		[DispId(109)]
		public virtual extern bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06001395 RID: 5013
		[DispId(110)]
		public virtual extern HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001396 RID: 5014
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x06001397 RID: 5015
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06001398 RID: 5016
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x06001399 RID: 5017
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x0600139A RID: 5018
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x0600139B RID: 5019
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x0600139C RID: 5020
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminateAll();

		// Token: 0x0600139D RID: 5021
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x0600139E RID: 5022
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x0600139F RID: 5023
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060013A0 RID: 5024
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060013A1 RID: 5025
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x060013A2 RID: 5026
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x060013A3 RID: 5027
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060013A4 RID: 5028
		[DispId(355)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x060013A5 RID: 5029
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float InchesToPoints([In] float Inches);

		// Token: 0x060013A6 RID: 5030
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float CentimetersToPoints([In] float Centimeters);

		// Token: 0x060013A7 RID: 5031
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float MillimetersToPoints([In] float Millimeters);

		// Token: 0x060013A8 RID: 5032
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PicasToPoints([In] float Picas);

		// Token: 0x060013A9 RID: 5033
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float LinesToPoints([In] float Lines);

		// Token: 0x060013AA RID: 5034
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToInches([In] float Points);

		// Token: 0x060013AB RID: 5035
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToCentimeters([In] float Points);

		// Token: 0x060013AC RID: 5036
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToMillimeters([In] float Points);

		// Token: 0x060013AD RID: 5037
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPicas([In] float Points);

		// Token: 0x060013AE RID: 5038
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToLines([In] float Points);

		// Token: 0x060013AF RID: 5039
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x060013B0 RID: 5040
		[DispId(386)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x060013B1 RID: 5041
		[DispId(111)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x060013B2 RID: 5042
		[DispId(112)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x060013B3 RID: 5043
		[DispId(113)]
		public virtual extern AutoCorrect AutoCorrectEmail { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
