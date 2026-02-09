using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000140 RID: 320
	[TypeLibType(4112)]
	[Guid("000208B4-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPageSetup
	{
		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06001573 RID: 5491
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06001574 RID: 5492
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06001575 RID: 5493
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001576 RID: 5494
		// (set) Token: 0x06001577 RID: 5495
		[DispId(1009)]
		bool BlackAndWhite { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001578 RID: 5496
		// (set) Token: 0x06001579 RID: 5497
		[DispId(1002)]
		double BottomMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x0600157A RID: 5498
		// (set) Token: 0x0600157B RID: 5499
		[DispId(1010)]
		string CenterFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x0600157C RID: 5500
		// (set) Token: 0x0600157D RID: 5501
		[DispId(1011)]
		string CenterHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600157E RID: 5502
		// (set) Token: 0x0600157F RID: 5503
		[DispId(1005)]
		bool CenterHorizontally { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06001580 RID: 5504
		// (set) Token: 0x06001581 RID: 5505
		[DispId(1006)]
		bool CenterVertically { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06001582 RID: 5506
		// (set) Token: 0x06001583 RID: 5507
		[DispId(1012)]
		XlObjectSize ChartSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06001584 RID: 5508
		// (set) Token: 0x06001585 RID: 5509
		[DispId(1020)]
		bool Draft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06001586 RID: 5510
		// (set) Token: 0x06001587 RID: 5511
		[DispId(1008)]
		int FirstPageNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06001588 RID: 5512
		// (set) Token: 0x06001589 RID: 5513
		[DispId(1013)]
		object FitToPagesTall { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600158A RID: 5514
		// (set) Token: 0x0600158B RID: 5515
		[DispId(1014)]
		object FitToPagesWide { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x0600158C RID: 5516
		// (set) Token: 0x0600158D RID: 5517
		[DispId(1015)]
		double FooterMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600158E RID: 5518
		// (set) Token: 0x0600158F RID: 5519
		[DispId(1016)]
		double HeaderMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06001590 RID: 5520
		// (set) Token: 0x06001591 RID: 5521
		[DispId(1017)]
		string LeftFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06001592 RID: 5522
		// (set) Token: 0x06001593 RID: 5523
		[DispId(1018)]
		string LeftHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06001594 RID: 5524
		// (set) Token: 0x06001595 RID: 5525
		[DispId(999)]
		double LeftMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06001596 RID: 5526
		// (set) Token: 0x06001597 RID: 5527
		[DispId(192)]
		XlOrder Order { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06001598 RID: 5528
		// (set) Token: 0x06001599 RID: 5529
		[DispId(134)]
		XlPageOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x0600159A RID: 5530
		// (set) Token: 0x0600159B RID: 5531
		[DispId(1007)]
		XlPaperSize PaperSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600159C RID: 5532
		// (set) Token: 0x0600159D RID: 5533
		[DispId(1019)]
		string PrintArea { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x0600159E RID: 5534
		// (set) Token: 0x0600159F RID: 5535
		[DispId(1004)]
		bool PrintGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060015A0 RID: 5536
		// (set) Token: 0x060015A1 RID: 5537
		[DispId(1003)]
		bool PrintHeadings { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060015A2 RID: 5538
		// (set) Token: 0x060015A3 RID: 5539
		[DispId(1021)]
		bool PrintNotes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060015A4 RID: 5540
		// (set) Token: 0x060015A5 RID: 5541
		[DispId(1022)]
		object PrintQuality { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060015A6 RID: 5542
		// (set) Token: 0x060015A7 RID: 5543
		[DispId(1023)]
		string PrintTitleColumns { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060015A8 RID: 5544
		// (set) Token: 0x060015A9 RID: 5545
		[DispId(1024)]
		string PrintTitleRows { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060015AA RID: 5546
		// (set) Token: 0x060015AB RID: 5547
		[DispId(1025)]
		string RightFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060015AC RID: 5548
		// (set) Token: 0x060015AD RID: 5549
		[DispId(1026)]
		string RightHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060015AE RID: 5550
		// (set) Token: 0x060015AF RID: 5551
		[DispId(1000)]
		double RightMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060015B0 RID: 5552
		// (set) Token: 0x060015B1 RID: 5553
		[DispId(1001)]
		double TopMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060015B2 RID: 5554
		// (set) Token: 0x060015B3 RID: 5555
		[DispId(663)]
		object Zoom { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060015B4 RID: 5556
		// (set) Token: 0x060015B5 RID: 5557
		[DispId(1524)]
		XlPrintLocation PrintComments { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060015B6 RID: 5558
		// (set) Token: 0x060015B7 RID: 5559
		[DispId(2149)]
		XlPrintErrors PrintErrors { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060015B8 RID: 5560
		[DispId(2150)]
		Graphic CenterHeaderPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060015B9 RID: 5561
		[DispId(2151)]
		Graphic CenterFooterPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060015BA RID: 5562
		[DispId(2152)]
		Graphic LeftHeaderPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x060015BB RID: 5563
		[DispId(2153)]
		Graphic LeftFooterPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x060015BC RID: 5564
		[DispId(2154)]
		Graphic RightHeaderPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x060015BD RID: 5565
		[DispId(2155)]
		Graphic RightFooterPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
