using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200011D RID: 285
	[Guid("00020918-0000-0000-C000-000000000046")]
	[DefaultMember("DefaultSize")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Envelope
	{
		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000AB2 RID: 2738
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000AB3 RID: 2739
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000AB4 RID: 2740
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000AB5 RID: 2741
		[DispId(1)]
		Range Address { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000AB6 RID: 2742
		[DispId(2)]
		Range ReturnAddress { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000AB7 RID: 2743
		// (set) Token: 0x06000AB8 RID: 2744
		[DispId(4)]
		bool DefaultPrintBarCode { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000AB9 RID: 2745
		// (set) Token: 0x06000ABA RID: 2746
		[DispId(5)]
		bool DefaultPrintFIMA { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000ABB RID: 2747
		// (set) Token: 0x06000ABC RID: 2748
		[DispId(6)]
		float DefaultHeight { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000ABD RID: 2749
		// (set) Token: 0x06000ABE RID: 2750
		[DispId(7)]
		float DefaultWidth { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000ABF RID: 2751
		// (set) Token: 0x06000AC0 RID: 2752
		[DispId(0)]
		[IndexerName("DefaultSize")]
		string DefaultSize { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000AC1 RID: 2753
		// (set) Token: 0x06000AC2 RID: 2754
		[DispId(9)]
		bool DefaultOmitReturnAddress { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000AC3 RID: 2755
		// (set) Token: 0x06000AC4 RID: 2756
		[DispId(12)]
		WdPaperTray FeedSource { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000AC5 RID: 2757
		// (set) Token: 0x06000AC6 RID: 2758
		[DispId(13)]
		float AddressFromLeft { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000AC7 RID: 2759
		// (set) Token: 0x06000AC8 RID: 2760
		[DispId(14)]
		float AddressFromTop { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000AC9 RID: 2761
		// (set) Token: 0x06000ACA RID: 2762
		[DispId(15)]
		float ReturnAddressFromLeft { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000ACB RID: 2763
		// (set) Token: 0x06000ACC RID: 2764
		[DispId(16)]
		float ReturnAddressFromTop { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000ACD RID: 2765
		[DispId(17)]
		Style AddressStyle { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000ACE RID: 2766
		[DispId(18)]
		Style ReturnAddressStyle { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000ACF RID: 2767
		// (set) Token: 0x06000AD0 RID: 2768
		[DispId(19)]
		WdEnvelopeOrientation DefaultOrientation { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000AD1 RID: 2769
		// (set) Token: 0x06000AD2 RID: 2770
		[DispId(20)]
		bool DefaultFaceUp { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AD3 RID: 2771
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation);

		// Token: 0x06000AD4 RID: 2772
		[DispId(102)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation);

		// Token: 0x06000AD5 RID: 2773
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateDocument();

		// Token: 0x06000AD6 RID: 2774
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Options();

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000AD7 RID: 2775
		// (set) Token: 0x06000AD8 RID: 2776
		[DispId(22)]
		bool Vertical { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000AD9 RID: 2777
		// (set) Token: 0x06000ADA RID: 2778
		[DispId(23)]
		float RecipientNamefromLeft { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000ADB RID: 2779
		// (set) Token: 0x06000ADC RID: 2780
		[DispId(24)]
		float RecipientNamefromTop { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000ADD RID: 2781
		// (set) Token: 0x06000ADE RID: 2782
		[DispId(25)]
		float RecipientPostalfromLeft { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000ADF RID: 2783
		// (set) Token: 0x06000AE0 RID: 2784
		[DispId(26)]
		float RecipientPostalfromTop { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000AE1 RID: 2785
		// (set) Token: 0x06000AE2 RID: 2786
		[DispId(27)]
		float SenderNamefromLeft { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000AE3 RID: 2787
		// (set) Token: 0x06000AE4 RID: 2788
		[DispId(28)]
		float SenderNamefromTop { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000AE5 RID: 2789
		// (set) Token: 0x06000AE6 RID: 2790
		[DispId(29)]
		float SenderPostalfromLeft { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000AE7 RID: 2791
		// (set) Token: 0x06000AE8 RID: 2792
		[DispId(30)]
		float SenderPostalfromTop { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AE9 RID: 2793
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromTop);

		// Token: 0x06000AEA RID: 2794
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromTop);
	}
}
