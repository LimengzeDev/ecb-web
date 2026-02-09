using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200020F RID: 527
	[Guid("00020898-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[InterfaceType(2)]
	[ComImport]
	public interface GroupObject
	{
		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x060029BA RID: 10682
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x060029BB RID: 10683
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x060029BC RID: 10684
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x060029BD RID: 10685
		[DispId(615)]
		Range BottomRightCell { [DispId(615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060029BE RID: 10686
		[DispId(602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x060029BF RID: 10687
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x060029C0 RID: 10688
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x060029C1 RID: 10689
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x060029C2 RID: 10690
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060029C3 RID: 10691
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x060029C4 RID: 10692
		// (set) Token: 0x060029C5 RID: 10693
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x060029C6 RID: 10694
		// (set) Token: 0x060029C7 RID: 10695
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x060029C8 RID: 10696
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x060029C9 RID: 10697
		// (set) Token: 0x060029CA RID: 10698
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x060029CB RID: 10699
		// (set) Token: 0x060029CC RID: 10700
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x060029CD RID: 10701
		// (set) Token: 0x060029CE RID: 10702
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x060029CF RID: 10703
		// (set) Token: 0x060029D0 RID: 10704
		[DispId(596)]
		string OnAction { [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x060029D1 RID: 10705
		// (set) Token: 0x060029D2 RID: 10706
		[DispId(617)]
		object Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x060029D3 RID: 10707
		// (set) Token: 0x060029D4 RID: 10708
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029D5 RID: 10709
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060029D6 RID: 10710
		[DispId(605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x060029D7 RID: 10711
		// (set) Token: 0x060029D8 RID: 10712
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x060029D9 RID: 10713
		[DispId(620)]
		Range TopLeftCell { [DispId(620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x060029DA RID: 10714
		// (set) Token: 0x060029DB RID: 10715
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x060029DC RID: 10716
		// (set) Token: 0x060029DD RID: 10717
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x060029DE RID: 10718
		[DispId(622)]
		int ZOrder { [DispId(622)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x060029DF RID: 10719
		[DispId(1528)]
		ShapeRange ShapeRange { [DispId(1528)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060029E0 RID: 10720
		[TypeLibFunc(1089)]
		[DispId(65563)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy27();

		// Token: 0x060029E1 RID: 10721
		[TypeLibFunc(1089)]
		[DispId(65564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy28();

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x060029E2 RID: 10722
		// (set) Token: 0x060029E3 RID: 10723
		[DispId(1063)]
		bool AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029E4 RID: 10724
		[DispId(65566)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy30();

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x060029E5 RID: 10725
		// (set) Token: 0x060029E6 RID: 10726
		[DispId(611)]
		object ArrowHeadLength { [DispId(611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x060029E7 RID: 10727
		// (set) Token: 0x060029E8 RID: 10728
		[DispId(612)]
		object ArrowHeadStyle { [DispId(612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x060029E9 RID: 10729
		// (set) Token: 0x060029EA RID: 10730
		[DispId(613)]
		object ArrowHeadWidth { [DispId(613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x060029EB RID: 10731
		// (set) Token: 0x060029EC RID: 10732
		[DispId(614)]
		bool AutoSize { [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x060029ED RID: 10733
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060029EE RID: 10734
		[TypeLibFunc(1089)]
		[DispId(65572)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy36();

		// Token: 0x060029EF RID: 10735
		[TypeLibFunc(1089)]
		[DispId(65573)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy37();

		// Token: 0x060029F0 RID: 10736
		[DispId(65574)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy38();

		// Token: 0x060029F1 RID: 10737
		[DispId(505)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x060029F2 RID: 10738
		// (set) Token: 0x060029F3 RID: 10739
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029F4 RID: 10740
		[DispId(65577)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy41();

		// Token: 0x060029F5 RID: 10741
		[DispId(65578)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy42();

		// Token: 0x060029F6 RID: 10742
		[TypeLibFunc(1089)]
		[DispId(65579)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy43();

		// Token: 0x060029F7 RID: 10743
		[DispId(65580)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy44();

		// Token: 0x060029F8 RID: 10744
		[DispId(65581)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy45();

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x060029F9 RID: 10745
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060029FA RID: 10746
		[DispId(65583)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy47();

		// Token: 0x060029FB RID: 10747
		[TypeLibFunc(1089)]
		[DispId(65584)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy48();

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x060029FC RID: 10748
		// (set) Token: 0x060029FD RID: 10749
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060029FE RID: 10750
		[DispId(65586)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy50();

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x060029FF RID: 10751
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002A00 RID: 10752
		[TypeLibFunc(1089)]
		[DispId(65588)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy52();

		// Token: 0x06002A01 RID: 10753
		[TypeLibFunc(1089)]
		[DispId(65589)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy53();

		// Token: 0x06002A02 RID: 10754
		[DispId(65590)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy54();

		// Token: 0x06002A03 RID: 10755
		[TypeLibFunc(1089)]
		[DispId(65591)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy55();

		// Token: 0x06002A04 RID: 10756
		[DispId(65592)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy56();

		// Token: 0x06002A05 RID: 10757
		[TypeLibFunc(1089)]
		[DispId(65593)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy57();

		// Token: 0x06002A06 RID: 10758
		[TypeLibFunc(1089)]
		[DispId(65594)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy58();

		// Token: 0x06002A07 RID: 10759
		[TypeLibFunc(1089)]
		[DispId(65595)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy59();

		// Token: 0x06002A08 RID: 10760
		[TypeLibFunc(1089)]
		[DispId(65596)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy60();

		// Token: 0x06002A09 RID: 10761
		[TypeLibFunc(1089)]
		[DispId(65597)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy61();

		// Token: 0x06002A0A RID: 10762
		[DispId(65598)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy62();

		// Token: 0x06002A0B RID: 10763
		[DispId(65599)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy63();

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06002A0C RID: 10764
		// (set) Token: 0x06002A0D RID: 10765
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002A0E RID: 10766
		[TypeLibFunc(1089)]
		[DispId(65601)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy65();

		// Token: 0x06002A0F RID: 10767
		[TypeLibFunc(1089)]
		[DispId(65602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy66();

		// Token: 0x06002A10 RID: 10768
		[DispId(65603)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy67();

		// Token: 0x06002A11 RID: 10769
		[TypeLibFunc(1089)]
		[DispId(65604)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy68();

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x06002A12 RID: 10770
		// (set) Token: 0x06002A13 RID: 10771
		[DispId(619)]
		bool RoundedCorners { [DispId(619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002A14 RID: 10772
		[DispId(65606)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy70();

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06002A15 RID: 10773
		// (set) Token: 0x06002A16 RID: 10774
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002A17 RID: 10775
		[TypeLibFunc(1089)]
		[DispId(65608)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy72();

		// Token: 0x06002A18 RID: 10776
		[TypeLibFunc(1089)]
		[DispId(65609)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy73();

		// Token: 0x06002A19 RID: 10777
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ungroup();

		// Token: 0x06002A1A RID: 10778
		[DispId(65611)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy75();

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x06002A1B RID: 10779
		// (set) Token: 0x06002A1C RID: 10780
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002A1D RID: 10781
		[TypeLibFunc(1089)]
		[DispId(65613)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy77();

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x06002A1E RID: 10782
		// (set) Token: 0x06002A1F RID: 10783
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
