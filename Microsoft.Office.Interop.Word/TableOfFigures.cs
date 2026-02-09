using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000114 RID: 276
	[Guid("00020921-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TableOfFigures
	{
		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000A14 RID: 2580
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000A15 RID: 2581
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000A16 RID: 2582
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000A17 RID: 2583
		// (set) Token: 0x06000A18 RID: 2584
		[DispId(1)]
		string Caption { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000A19 RID: 2585
		// (set) Token: 0x06000A1A RID: 2586
		[DispId(2)]
		bool IncludeLabel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000A1B RID: 2587
		// (set) Token: 0x06000A1C RID: 2588
		[DispId(3)]
		bool RightAlignPageNumbers { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000A1D RID: 2589
		// (set) Token: 0x06000A1E RID: 2590
		[DispId(4)]
		bool UseHeadingStyles { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000A1F RID: 2591
		// (set) Token: 0x06000A20 RID: 2592
		[DispId(5)]
		int LowerHeadingLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000A21 RID: 2593
		// (set) Token: 0x06000A22 RID: 2594
		[DispId(6)]
		int UpperHeadingLevel { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000A23 RID: 2595
		// (set) Token: 0x06000A24 RID: 2596
		[DispId(7)]
		bool IncludePageNumbers { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000A25 RID: 2597
		[DispId(8)]
		Range Range { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000A26 RID: 2598
		// (set) Token: 0x06000A27 RID: 2599
		[DispId(9)]
		bool UseFields { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000A28 RID: 2600
		// (set) Token: 0x06000A29 RID: 2601
		[DispId(10)]
		string TableID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000A2A RID: 2602
		[DispId(11)]
		HeadingStyles HeadingStyles { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000A2B RID: 2603
		// (set) Token: 0x06000A2C RID: 2604
		[DispId(12)]
		WdTabLeader TabLeader { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A2D RID: 2605
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000A2E RID: 2606
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdatePageNumbers();

		// Token: 0x06000A2F RID: 2607
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000A30 RID: 2608
		// (set) Token: 0x06000A31 RID: 2609
		[DispId(13)]
		bool UseHyperlinks { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000A32 RID: 2610
		// (set) Token: 0x06000A33 RID: 2611
		[DispId(14)]
		bool HidePageNumbersInWeb { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
