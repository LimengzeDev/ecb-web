using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000074 RID: 116
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[Guid("000C0322-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Assistant : _IMsoDispObj
	{
		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060004BF RID: 1215
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060004C0 RID: 1216
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060004C1 RID: 1217
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060004C2 RID: 1218
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] int xLeft, [In] int yTop);

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060004C4 RID: 1220
		// (set) Token: 0x060004C3 RID: 1219
		[DispId(1610809346)]
		int Top { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060004C6 RID: 1222
		// (set) Token: 0x060004C5 RID: 1221
		[DispId(1610809348)]
		int Left { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004C7 RID: 1223
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x060004C8 RID: 1224
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartWizard([In] bool On, [MarshalAs(UnmanagedType.BStr)] [In] string Callback, [In] int PrivateX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomTeaser, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right);

		// Token: 0x060004C9 RID: 1225
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndWizard([In] int WizardID, [In] bool varfSuccess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation);

		// Token: 0x060004CA RID: 1226
		[DispId(1610809353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateWizard([In] int WizardID, [In] MsoWizardActType act, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation);

		// Token: 0x060004CB RID: 1227
		[DispId(1610809354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTips();

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060004CC RID: 1228
		[DispId(1610809355)]
		Balloon NewBalloon { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060004CD RID: 1229
		[DispId(1610809356)]
		MsoBalloonErrorType BalloonError { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060004CE RID: 1230
		// (set) Token: 0x060004CF RID: 1231
		[DispId(1610809357)]
		bool Visible { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060004D0 RID: 1232
		// (set) Token: 0x060004D1 RID: 1233
		[DispId(1610809359)]
		MsoAnimationType Animation { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060004D2 RID: 1234
		// (set) Token: 0x060004D3 RID: 1235
		[DispId(1610809361)]
		bool Reduced { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060004D5 RID: 1237
		// (set) Token: 0x060004D4 RID: 1236
		[DispId(1610809363)]
		bool AssistWithHelp { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060004D7 RID: 1239
		// (set) Token: 0x060004D6 RID: 1238
		[DispId(1610809365)]
		bool AssistWithWizards { [DispId(1610809365)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809365)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060004D9 RID: 1241
		// (set) Token: 0x060004D8 RID: 1240
		[DispId(1610809367)]
		bool AssistWithAlerts { [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060004DB RID: 1243
		// (set) Token: 0x060004DA RID: 1242
		[DispId(1610809369)]
		bool MoveWhenInTheWay { [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060004DD RID: 1245
		// (set) Token: 0x060004DC RID: 1244
		[DispId(1610809371)]
		bool Sounds { [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060004DF RID: 1247
		// (set) Token: 0x060004DE RID: 1246
		[DispId(1610809373)]
		bool FeatureTips { [DispId(1610809373)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809373)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060004E1 RID: 1249
		// (set) Token: 0x060004E0 RID: 1248
		[DispId(1610809375)]
		bool MouseTips { [DispId(1610809375)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809375)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060004E3 RID: 1251
		// (set) Token: 0x060004E2 RID: 1250
		[DispId(1610809377)]
		bool KeyboardShortcutTips { [DispId(1610809377)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809377)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060004E5 RID: 1253
		// (set) Token: 0x060004E4 RID: 1252
		[DispId(1610809379)]
		bool HighPriorityTips { [DispId(1610809379)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809379)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060004E7 RID: 1255
		// (set) Token: 0x060004E6 RID: 1254
		[DispId(1610809381)]
		bool TipOfDay { [DispId(1610809381)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809381)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060004E9 RID: 1257
		// (set) Token: 0x060004E8 RID: 1256
		[DispId(1610809383)]
		bool GuessHelp { [DispId(1610809383)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809383)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060004EB RID: 1259
		// (set) Token: 0x060004EA RID: 1258
		[DispId(1610809385)]
		bool SearchWhenProgramming { [DispId(1610809385)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809385)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060004EC RID: 1260
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060004ED RID: 1261
		// (set) Token: 0x060004EE RID: 1262
		[DispId(1610809388)]
		string FileName { [DispId(1610809388)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809388)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060004EF RID: 1263
		[DispId(1610809390)]
		string Name { [DispId(1610809390)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060004F0 RID: 1264
		// (set) Token: 0x060004F1 RID: 1265
		[DispId(1610809391)]
		bool On { [DispId(1610809391)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809391)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004F2 RID: 1266
		[DispId(1610809393)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DoAlert([MarshalAs(UnmanagedType.BStr)] [In] string bstrAlertTitle, [MarshalAs(UnmanagedType.BStr)] [In] string bstrAlertText, [In] MsoAlertButtonType alb, [In] MsoAlertIconType alc, [In] MsoAlertDefaultType ald, [In] MsoAlertCancelType alq, [In] bool varfSysAlert);
	}
}
