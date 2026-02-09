using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000122 RID: 290
	[TypeLibType(4288)]
	[Guid("00020913-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TableOfContents
	{
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000B2A RID: 2858
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000B2B RID: 2859
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000B2C RID: 2860
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000B2D RID: 2861
		// (set) Token: 0x06000B2E RID: 2862
		[DispId(1)]
		bool UseHeadingStyles { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06000B2F RID: 2863
		// (set) Token: 0x06000B30 RID: 2864
		[DispId(2)]
		bool UseFields { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06000B31 RID: 2865
		// (set) Token: 0x06000B32 RID: 2866
		[DispId(3)]
		int UpperHeadingLevel { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06000B33 RID: 2867
		// (set) Token: 0x06000B34 RID: 2868
		[DispId(4)]
		int LowerHeadingLevel { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000B35 RID: 2869
		// (set) Token: 0x06000B36 RID: 2870
		[DispId(5)]
		string TableID { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06000B37 RID: 2871
		[DispId(6)]
		HeadingStyles HeadingStyles { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06000B38 RID: 2872
		// (set) Token: 0x06000B39 RID: 2873
		[DispId(7)]
		bool RightAlignPageNumbers { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06000B3A RID: 2874
		// (set) Token: 0x06000B3B RID: 2875
		[DispId(8)]
		bool IncludePageNumbers { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06000B3C RID: 2876
		[DispId(9)]
		Range Range { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06000B3D RID: 2877
		// (set) Token: 0x06000B3E RID: 2878
		[DispId(10)]
		WdTabLeader TabLeader { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B3F RID: 2879
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000B40 RID: 2880
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdatePageNumbers();

		// Token: 0x06000B41 RID: 2881
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06000B42 RID: 2882
		// (set) Token: 0x06000B43 RID: 2883
		[DispId(11)]
		bool UseHyperlinks { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06000B44 RID: 2884
		// (set) Token: 0x06000B45 RID: 2885
		[DispId(12)]
		bool HidePageNumbersInWeb { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
