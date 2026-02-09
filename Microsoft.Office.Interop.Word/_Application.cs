using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C2 RID: 194
	[TypeLibType(4304)]
	[DefaultMember("Name")]
	[Guid("00020970-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Application
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5
		[DispId(6)]
		Documents Documents { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000006 RID: 6
		[DispId(2)]
		Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000007 RID: 7
		[DispId(3)]
		Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000008 RID: 8
		[DispId(4)]
		Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000009 RID: 9
		[DispId(5)]
		Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000A RID: 10
		[DispId(1)]
		object WordBasic { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000B RID: 11
		[DispId(7)]
		RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600000C RID: 12
		[DispId(8)]
		Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600000D RID: 13
		[DispId(9)]
		System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600000E RID: 14
		[DispId(10)]
		AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600000F RID: 15
		[DispId(11)]
		FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000010 RID: 16
		[DispId(12)]
		FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000011 RID: 17
		[DispId(13)]
		FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000012 RID: 18
		[DispId(14)]
		Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000013 RID: 19
		[DispId(15)]
		Assistant Assistant { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000014 RID: 20
		[DispId(16)]
		Browser Browser { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000015 RID: 21
		[DispId(17)]
		FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000016 RID: 22
		[DispId(18)]
		MailingLabel MailingLabel { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000017 RID: 23
		[DispId(19)]
		Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000018 RID: 24
		[DispId(20)]
		CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000019 RID: 25
		[DispId(21)]
		AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600001A RID: 26
		[DispId(22)]
		AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600001B RID: 27
		// (set) Token: 0x0600001C RID: 28
		[DispId(23)]
		bool Visible { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600001D RID: 29
		[DispId(24)]
		string Version { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600001E RID: 30
		// (set) Token: 0x0600001F RID: 31
		[DispId(26)]
		bool ScreenUpdating { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000020 RID: 32
		// (set) Token: 0x06000021 RID: 33
		[DispId(27)]
		bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000022 RID: 34
		[DispId(28)]
		Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000023 RID: 35
		// (set) Token: 0x06000024 RID: 36
		[DispId(29)]
		bool DisplayStatusBar { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000025 RID: 37
		[DispId(30)]
		bool SpecialMode { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000026 RID: 38
		[DispId(33)]
		int UsableWidth { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000027 RID: 39
		[DispId(34)]
		int UsableHeight { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000028 RID: 40
		[DispId(36)]
		bool MathCoprocessorAvailable { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000029 RID: 41
		[DispId(37)]
		bool MouseAvailable { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600002A RID: 42
		[DispId(46)]
		object International { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600002B RID: 43
		[DispId(47)]
		string Build { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600002C RID: 44
		[DispId(48)]
		bool CapsLock { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600002D RID: 45
		[DispId(49)]
		bool NumLock { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600002E RID: 46
		// (set) Token: 0x0600002F RID: 47
		[DispId(52)]
		string UserName { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000030 RID: 48
		// (set) Token: 0x06000031 RID: 49
		[DispId(53)]
		string UserInitials { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000032 RID: 50
		// (set) Token: 0x06000033 RID: 51
		[DispId(54)]
		string UserAddress { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000034 RID: 52
		[DispId(55)]
		object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000035 RID: 53
		// (set) Token: 0x06000036 RID: 54
		[DispId(56)]
		bool DisplayRecentFiles { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000037 RID: 55
		[DispId(57)]
		CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000038 RID: 56
		[DispId(59)]
		SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000039 RID: 57
		[DispId(61)]
		VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600003A RID: 58
		// (set) Token: 0x0600003B RID: 59
		[DispId(64)]
		string DefaultSaveFormat { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600003C RID: 60
		[DispId(65)]
		ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600003D RID: 61
		// (set) Token: 0x0600003E RID: 62
		[DispId(66)]
		string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600003F RID: 63
		[DispId(67)]
		Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000040 RID: 64
		// (set) Token: 0x06000041 RID: 65
		[DispId(68)]
		object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000042 RID: 66
		[DispId(69)]
		KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000043 RID: 67
		[DispId(70)]
		KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000044 RID: 68
		[DispId(71)]
		KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000045 RID: 69
		// (set) Token: 0x06000046 RID: 70
		[DispId(80)]
		string Caption { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000047 RID: 71
		[DispId(81)]
		string Path { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000048 RID: 72
		// (set) Token: 0x06000049 RID: 73
		[DispId(82)]
		bool DisplayScrollBars { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600004A RID: 74
		// (set) Token: 0x0600004B RID: 75
		[DispId(83)]
		string StartupPath { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600004C RID: 76
		[DispId(85)]
		int BackgroundSavingStatus { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600004D RID: 77
		[DispId(86)]
		int BackgroundPrintingStatus { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600004E RID: 78
		// (set) Token: 0x0600004F RID: 79
		[DispId(87)]
		int Left { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000050 RID: 80
		// (set) Token: 0x06000051 RID: 81
		[DispId(88)]
		int Top { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000052 RID: 82
		// (set) Token: 0x06000053 RID: 83
		[DispId(89)]
		int Width { [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000054 RID: 84
		// (set) Token: 0x06000055 RID: 85
		[DispId(90)]
		int Height { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000056 RID: 86
		// (set) Token: 0x06000057 RID: 87
		[DispId(91)]
		WdWindowState WindowState { [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000058 RID: 88
		// (set) Token: 0x06000059 RID: 89
		[DispId(92)]
		bool DisplayAutoCompleteTips { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600005A RID: 90
		[DispId(93)]
		Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600005B RID: 91
		// (set) Token: 0x0600005C RID: 92
		[DispId(94)]
		WdAlertLevel DisplayAlerts { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600005D RID: 93
		[DispId(95)]
		Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600005E RID: 94
		[DispId(96)]
		string PathSeparator { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700004A RID: 74
		// (set) Token: 0x0600005F RID: 95
		[DispId(97)]
		string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000060 RID: 96
		[DispId(98)]
		bool MAPIAvailable { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000061 RID: 97
		// (set) Token: 0x06000062 RID: 98
		[DispId(99)]
		bool DisplayScreenTips { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000063 RID: 99
		// (set) Token: 0x06000064 RID: 100
		[DispId(100)]
		WdEnableCancelKey EnableCancelKey { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000065 RID: 101
		[DispId(101)]
		bool UserControl { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000066 RID: 102
		[DispId(103)]
		FileSearch FileSearch { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000067 RID: 103
		[DispId(104)]
		WdMailSystem MailSystem { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000068 RID: 104
		// (set) Token: 0x06000069 RID: 105
		[DispId(105)]
		string DefaultTableSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600006A RID: 106
		// (set) Token: 0x0600006B RID: 107
		[DispId(106)]
		bool ShowVisualBasicEditor { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600006C RID: 108
		// (set) Token: 0x0600006D RID: 109
		[DispId(108)]
		string BrowseExtraFileTypes { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600006E RID: 110
		[DispId(109)]
		bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600006F RID: 111
		[DispId(110)]
		HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000070 RID: 112
		[DispId(348)]
		MailMessage MailMessage { [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000071 RID: 113
		[DispId(386)]
		bool FocusInMailHeader { [DispId(386)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000072 RID: 114
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x06000073 RID: 115
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScreenRefresh();

		// Token: 0x06000074 RID: 116
		[TypeLibFunc(64)]
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x06000075 RID: 117
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LookupNameProperties([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000076 RID: 118
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SubstituteFont([MarshalAs(UnmanagedType.BStr)] [In] string UnavailableFont, [MarshalAs(UnmanagedType.BStr)] [In] string SubstituteFont);

		// Token: 0x06000077 RID: 119
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x06000078 RID: 120
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06000079 RID: 121
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x0600007A RID: 122
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x0600007B RID: 123
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x0600007C RID: 124
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDETerminate([In] int Channel);

		// Token: 0x0600007D RID: 125
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDETerminateAll();

		// Token: 0x0600007E RID: 126
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x0600007F RID: 127
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x06000080 RID: 128
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OrganizerCopy([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Destination, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x06000081 RID: 129
		[DispId(319)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OrganizerDelete([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x06000082 RID: 130
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OrganizerRename([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] WdOrganizerObject Object);

		// Token: 0x06000083 RID: 131
		[DispId(321)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddAddress([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array TagID, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array Value);

		// Token: 0x06000084 RID: 132
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetAddress([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplaySelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CheckNamesDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecentAddressesChoice, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateRecentAddresses);

		// Token: 0x06000085 RID: 133
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CheckGrammar([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06000086 RID: 134
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06000087 RID: 135
		[DispId(326)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetIgnoreAll();

		// Token: 0x06000088 RID: 136
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06000089 RID: 137
		[DispId(328)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoBack();

		// Token: 0x0600008A RID: 138
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x0600008B RID: 139
		[DispId(330)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutomaticChange();

		// Token: 0x0600008C RID: 140
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowMe();

		// Token: 0x0600008D RID: 141
		[DispId(332)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HelpTool();

		// Token: 0x0600008E RID: 142
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x0600008F RID: 143
		[DispId(346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListCommands([In] bool ListAllCommands);

		// Token: 0x06000090 RID: 144
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowClipboard();

		// Token: 0x06000091 RID: 145
		[DispId(350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OnTime([MarshalAs(UnmanagedType.Struct)] [In] ref object When, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Tolerance);

		// Token: 0x06000092 RID: 146
		[DispId(351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextLetter();

		// Token: 0x06000093 RID: 147
		[DispId(353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		short MountVolume([MarshalAs(UnmanagedType.BStr)] [In] string Zone, [MarshalAs(UnmanagedType.BStr)] [In] string Server, [MarshalAs(UnmanagedType.BStr)] [In] string Volume, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object User, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UserPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VolumePassword);

		// Token: 0x06000094 RID: 148
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06000095 RID: 149
		[DispId(356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendFax();

		// Token: 0x06000096 RID: 150
		[DispId(357)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x06000097 RID: 151
		[TypeLibFunc(64)]
		[DispId(358)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RunOld([MarshalAs(UnmanagedType.BStr)] [In] string MacroName);

		// Token: 0x06000098 RID: 152
		[DispId(359)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoForward();

		// Token: 0x06000099 RID: 153
		[DispId(360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] int Left, [In] int Top);

		// Token: 0x0600009A RID: 154
		[DispId(361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize([In] int Width, [In] int Height);

		// Token: 0x0600009B RID: 155
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float InchesToPoints([In] float Inches);

		// Token: 0x0600009C RID: 156
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float CentimetersToPoints([In] float Centimeters);

		// Token: 0x0600009D RID: 157
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float MillimetersToPoints([In] float Millimeters);

		// Token: 0x0600009E RID: 158
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PicasToPoints([In] float Picas);

		// Token: 0x0600009F RID: 159
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float LinesToPoints([In] float Lines);

		// Token: 0x060000A0 RID: 160
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToInches([In] float Points);

		// Token: 0x060000A1 RID: 161
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToCentimeters([In] float Points);

		// Token: 0x060000A2 RID: 162
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToMillimeters([In] float Points);

		// Token: 0x060000A3 RID: 163
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToPicas([In] float Points);

		// Token: 0x060000A4 RID: 164
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToLines([In] float Points);

		// Token: 0x060000A5 RID: 165
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060000A6 RID: 166
		[DispId(387)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x060000A7 RID: 167
		[DispId(388)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x060000A8 RID: 168
		[DispId(400)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void KeyboardLatin();

		// Token: 0x060000A9 RID: 169
		[DispId(401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void KeyboardBidi();

		// Token: 0x060000AA RID: 170
		[DispId(402)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleKeyboard();

		// Token: 0x060000AB RID: 171
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Keyboard([In] int LangId = 0);

		// Token: 0x060000AC RID: 172
		[DispId(404)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ProductCode();

		// Token: 0x060000AD RID: 173
		[DispId(405)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DefaultWebOptions DefaultWebOptions();

		// Token: 0x060000AE RID: 174
		[TypeLibFunc(64)]
		[DispId(407)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DiscussionSupport([MarshalAs(UnmanagedType.Struct)] [In] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] ref object cid, [MarshalAs(UnmanagedType.Struct)] [In] ref object piCSE);

		// Token: 0x060000AF RID: 175
		[DispId(414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDefaultTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdDocumentMedium DocumentType);

		// Token: 0x060000B0 RID: 176
		[DispId(416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetDefaultTheme([In] WdDocumentMedium DocumentType);

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000B1 RID: 177
		[DispId(389)]
		EmailOptions EmailOptions { [DispId(389)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000B2 RID: 178
		[DispId(391)]
		MsoLanguageID Language { [DispId(391)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000B3 RID: 179
		[DispId(111)]
		COMAddIns COMAddIns { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000B4 RID: 180
		// (set) Token: 0x060000B5 RID: 181
		[DispId(112)]
		bool CheckLanguage { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000B6 RID: 182
		[DispId(403)]
		LanguageSettings LanguageSettings { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000B7 RID: 183
		[DispId(406)]
		bool Dummy1 { [TypeLibFunc(64)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000B8 RID: 184
		[DispId(409)]
		AnswerWizard AnswerWizard { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000B9 RID: 185
		// (set) Token: 0x060000BA RID: 186
		[DispId(447)]
		MsoFeatureInstall FeatureInstall { [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000BB RID: 187
		[TypeLibFunc(64)]
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x060000BC RID: 188
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Run([MarshalAs(UnmanagedType.BStr)] [In] string MacroName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg30);

		// Token: 0x060000BD RID: 189
		[DispId(448)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000BE RID: 190
		// (set) Token: 0x060000BF RID: 191
		[DispId(449)]
		MsoAutomationSecurity AutomationSecurity { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000C0 RID: 192
		[DispId(450)]
		FileDialog FileDialog { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000C1 RID: 193
		// (set) Token: 0x060000C2 RID: 194
		[DispId(451)]
		string EmailTemplate { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000C3 RID: 195
		// (set) Token: 0x060000C4 RID: 196
		[DispId(452)]
		bool ShowWindowsInTaskbar { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000C5 RID: 197
		[DispId(454)]
		NewFile NewDocument { [DispId(454)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000C6 RID: 198
		// (set) Token: 0x060000C7 RID: 199
		[DispId(455)]
		bool ShowStartupDialog { [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000C8 RID: 200
		[DispId(456)]
		AutoCorrect AutoCorrectEmail { [DispId(456)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000C9 RID: 201
		[DispId(457)]
		TaskPanes TaskPanes { [DispId(457)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000CA RID: 202
		// (set) Token: 0x060000CB RID: 203
		[DispId(459)]
		bool DefaultLegalBlackline { [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000CC RID: 204
		[TypeLibFunc(64)]
		[DispId(458)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Dummy2();

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000CD RID: 205
		[DispId(460)]
		SmartTagRecognizers SmartTagRecognizers { [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000CE RID: 206
		[DispId(461)]
		SmartTagTypes SmartTagTypes { [DispId(461)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000CF RID: 207
		[DispId(463)]
		XMLNamespaces XMLNamespaces { [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000D0 RID: 208
		[DispId(464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PutFocusInMailHeader();

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000D1 RID: 209
		[DispId(465)]
		bool ArbitraryXMLSupportAvailable { [DispId(465)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
