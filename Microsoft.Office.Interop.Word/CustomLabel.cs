using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000120 RID: 288
	[TypeLibType(4288)]
	[Guid("00020915-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CustomLabel
	{
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000B03 RID: 2819
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000B04 RID: 2820
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000B05 RID: 2821
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000B06 RID: 2822
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000B07 RID: 2823
		// (set) Token: 0x06000B08 RID: 2824
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000B09 RID: 2825
		// (set) Token: 0x06000B0A RID: 2826
		[DispId(3)]
		float TopMargin { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000B0B RID: 2827
		// (set) Token: 0x06000B0C RID: 2828
		[DispId(4)]
		float SideMargin { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000B0D RID: 2829
		// (set) Token: 0x06000B0E RID: 2830
		[DispId(5)]
		float Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000B0F RID: 2831
		// (set) Token: 0x06000B10 RID: 2832
		[DispId(6)]
		float Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000B11 RID: 2833
		// (set) Token: 0x06000B12 RID: 2834
		[DispId(7)]
		float VerticalPitch { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000B13 RID: 2835
		// (set) Token: 0x06000B14 RID: 2836
		[DispId(8)]
		float HorizontalPitch { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000B15 RID: 2837
		// (set) Token: 0x06000B16 RID: 2838
		[DispId(9)]
		int NumberAcross { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000B17 RID: 2839
		// (set) Token: 0x06000B18 RID: 2840
		[DispId(10)]
		int NumberDown { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000B19 RID: 2841
		[DispId(11)]
		bool DotMatrix { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000B1A RID: 2842
		// (set) Token: 0x06000B1B RID: 2843
		[DispId(12)]
		WdCustomLabelPageSize PageSize { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000B1C RID: 2844
		[DispId(13)]
		bool Valid { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B1D RID: 2845
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
