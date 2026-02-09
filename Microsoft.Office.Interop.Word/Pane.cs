using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D4 RID: 212
	[Guid("00020960-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Pane
	{
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000378 RID: 888
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000379 RID: 889
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600037A RID: 890
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600037B RID: 891
		[DispId(1)]
		Document Document { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600037C RID: 892
		[DispId(3)]
		Selection Selection { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600037D RID: 893
		// (set) Token: 0x0600037E RID: 894
		[DispId(4)]
		bool DisplayRulers { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600037F RID: 895
		// (set) Token: 0x06000380 RID: 896
		[DispId(5)]
		bool DisplayVerticalRuler { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000381 RID: 897
		[DispId(7)]
		Zooms Zooms { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000382 RID: 898
		[DispId(9)]
		int Index { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000383 RID: 899
		[DispId(10)]
		View View { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000384 RID: 900
		[DispId(11)]
		Pane Next { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000385 RID: 901
		[DispId(12)]
		Pane Previous { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000386 RID: 902
		// (set) Token: 0x06000387 RID: 903
		[DispId(13)]
		int HorizontalPercentScrolled { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000388 RID: 904
		// (set) Token: 0x06000389 RID: 905
		[DispId(14)]
		int VerticalPercentScrolled { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600038A RID: 906
		// (set) Token: 0x0600038B RID: 907
		[DispId(15)]
		int MinimumFontSize { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600038C RID: 908
		// (set) Token: 0x0600038D RID: 909
		[DispId(16)]
		bool BrowseToWindow { [TypeLibFunc(64)] [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600038E RID: 910
		[DispId(17)]
		int BrowseWidth { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600038F RID: 911
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06000390 RID: 912
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06000391 RID: 913
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x06000392 RID: 914
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x06000393 RID: 915
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoScroll([In] int Velocity);

		// Token: 0x06000394 RID: 916
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PageScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up);

		// Token: 0x06000395 RID: 917
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewFrameset();

		// Token: 0x06000396 RID: 918
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TOCInFrameset();

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000397 RID: 919
		[DispId(18)]
		Frameset Frameset { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000398 RID: 920
		[DispId(19)]
		Pages Pages { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
