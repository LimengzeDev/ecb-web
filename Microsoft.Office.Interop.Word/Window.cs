using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D2 RID: 210
	[TypeLibType(4288)]
	[Guid("00020962-0000-0000-C000-000000000046")]
	[DefaultMember("Caption")]
	[ComImport]
	public interface Window
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600031D RID: 797
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600031E RID: 798
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600031F RID: 799
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000320 RID: 800
		[DispId(1)]
		Pane ActivePane { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000321 RID: 801
		[DispId(2)]
		Document Document { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000322 RID: 802
		[DispId(3)]
		Panes Panes { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000323 RID: 803
		[DispId(4)]
		Selection Selection { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000324 RID: 804
		// (set) Token: 0x06000325 RID: 805
		[DispId(5)]
		int Left { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000326 RID: 806
		// (set) Token: 0x06000327 RID: 807
		[DispId(6)]
		int Top { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000328 RID: 808
		// (set) Token: 0x06000329 RID: 809
		[DispId(7)]
		int Width { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600032A RID: 810
		// (set) Token: 0x0600032B RID: 811
		[DispId(8)]
		int Height { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600032C RID: 812
		// (set) Token: 0x0600032D RID: 813
		[DispId(9)]
		bool Split { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600032E RID: 814
		// (set) Token: 0x0600032F RID: 815
		[DispId(10)]
		int SplitVertical { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000330 RID: 816
		// (set) Token: 0x06000331 RID: 817
		[DispId(0)]
		[IndexerName("Caption")]
		string Caption { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000332 RID: 818
		// (set) Token: 0x06000333 RID: 819
		[DispId(11)]
		WdWindowState WindowState { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000334 RID: 820
		// (set) Token: 0x06000335 RID: 821
		[DispId(12)]
		bool DisplayRulers { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000336 RID: 822
		// (set) Token: 0x06000337 RID: 823
		[DispId(13)]
		bool DisplayVerticalRuler { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000338 RID: 824
		[DispId(14)]
		View View { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000339 RID: 825
		[DispId(15)]
		WdWindowType Type { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600033A RID: 826
		[DispId(16)]
		Window Next { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600033B RID: 827
		[DispId(17)]
		Window Previous { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600033C RID: 828
		[DispId(18)]
		int WindowNumber { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600033D RID: 829
		// (set) Token: 0x0600033E RID: 830
		[DispId(19)]
		bool DisplayVerticalScrollBar { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600033F RID: 831
		// (set) Token: 0x06000340 RID: 832
		[DispId(20)]
		bool DisplayHorizontalScrollBar { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000341 RID: 833
		// (set) Token: 0x06000342 RID: 834
		[DispId(21)]
		float StyleAreaWidth { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000343 RID: 835
		// (set) Token: 0x06000344 RID: 836
		[DispId(22)]
		bool DisplayScreenTips { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000345 RID: 837
		// (set) Token: 0x06000346 RID: 838
		[DispId(23)]
		int HorizontalPercentScrolled { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000347 RID: 839
		// (set) Token: 0x06000348 RID: 840
		[DispId(24)]
		int VerticalPercentScrolled { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000349 RID: 841
		// (set) Token: 0x0600034A RID: 842
		[DispId(25)]
		bool DocumentMap { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600034B RID: 843
		[DispId(26)]
		bool Active { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600034C RID: 844
		// (set) Token: 0x0600034D RID: 845
		[DispId(27)]
		int DocumentMapPercentWidth { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600034E RID: 846
		[DispId(28)]
		int Index { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600034F RID: 847
		// (set) Token: 0x06000350 RID: 848
		[DispId(30)]
		WdIMEMode IMEMode { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000351 RID: 849
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06000352 RID: 850
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x06000353 RID: 851
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x06000354 RID: 852
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x06000355 RID: 853
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x06000356 RID: 854
		[DispId(107)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x06000357 RID: 855
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PageScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up);

		// Token: 0x06000358 RID: 856
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x06000359 RID: 857
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RangeFromPoint([In] int x, [In] int y);

		// Token: 0x0600035A RID: 858
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScrollIntoView([MarshalAs(UnmanagedType.IDispatch)] [In] object obj, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start);

		// Token: 0x0600035B RID: 859
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetPoint(out int ScreenPixelsLeft, out int ScreenPixelsTop, out int ScreenPixelsWidth, out int ScreenPixelsHeight, [MarshalAs(UnmanagedType.IDispatch)] [In] object obj);

		// Token: 0x0600035C RID: 860
		[TypeLibFunc(64)]
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600035D RID: 861
		[DispId(31)]
		int UsableWidth { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600035E RID: 862
		[DispId(32)]
		int UsableHeight { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600035F RID: 863
		// (set) Token: 0x06000360 RID: 864
		[DispId(33)]
		bool EnvelopeVisible { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000361 RID: 865
		// (set) Token: 0x06000362 RID: 866
		[DispId(35)]
		bool DisplayRightRuler { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000363 RID: 867
		// (set) Token: 0x06000364 RID: 868
		[DispId(34)]
		bool DisplayLeftScrollBar { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000365 RID: 869
		// (set) Token: 0x06000366 RID: 870
		[DispId(36)]
		bool Visible { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000367 RID: 871
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x06000368 RID: 872
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleShowAllReviewers();

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000369 RID: 873
		// (set) Token: 0x0600036A RID: 874
		[DispId(37)]
		bool Thumbnails { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
