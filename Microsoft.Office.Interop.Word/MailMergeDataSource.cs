using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000118 RID: 280
	[TypeLibType(4288)]
	[Guid("0002091D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMergeDataSource
	{
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000A7B RID: 2683
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000A7C RID: 2684
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000A7D RID: 2685
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000A7E RID: 2686
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000A7F RID: 2687
		[DispId(2)]
		string HeaderSourceName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000A80 RID: 2688
		[DispId(3)]
		WdMailMergeDataSource Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000A81 RID: 2689
		[DispId(4)]
		WdMailMergeDataSource HeaderSourceType { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000A82 RID: 2690
		[DispId(5)]
		string ConnectString { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000A83 RID: 2691
		// (set) Token: 0x06000A84 RID: 2692
		[DispId(6)]
		string QueryString { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000A85 RID: 2693
		// (set) Token: 0x06000A86 RID: 2694
		[DispId(7)]
		WdMailMergeActiveRecord ActiveRecord { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000A87 RID: 2695
		// (set) Token: 0x06000A88 RID: 2696
		[DispId(8)]
		int FirstRecord { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000A89 RID: 2697
		// (set) Token: 0x06000A8A RID: 2698
		[DispId(9)]
		int LastRecord { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000A8B RID: 2699
		[DispId(10)]
		MailMergeFieldNames FieldNames { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000A8C RID: 2700
		[DispId(11)]
		MailMergeDataFields DataFields { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000A8D RID: 2701
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool FindRecord2000([MarshalAs(UnmanagedType.BStr)] [In] string FindText, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000A8E RID: 2702
		[DispId(12)]
		int RecordCount { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000A8F RID: 2703
		// (set) Token: 0x06000A90 RID: 2704
		[DispId(13)]
		bool Included { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000A91 RID: 2705
		// (set) Token: 0x06000A92 RID: 2706
		[DispId(14)]
		bool InvalidAddress { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000A93 RID: 2707
		// (set) Token: 0x06000A94 RID: 2708
		[DispId(15)]
		string InvalidComments { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000A95 RID: 2709
		[DispId(16)]
		MappedDataFields MappedDataFields { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000A96 RID: 2710
		[DispId(17)]
		string TableName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000A97 RID: 2711
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool FindRecord([MarshalAs(UnmanagedType.BStr)] [In] string FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Field);

		// Token: 0x06000A98 RID: 2712
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAllIncludedFlags([In] bool Included);

		// Token: 0x06000A99 RID: 2713
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAllErrorFlags([In] bool Invalid, [MarshalAs(UnmanagedType.BStr)] [In] string InvalidComment);

		// Token: 0x06000A9A RID: 2714
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();
	}
}
