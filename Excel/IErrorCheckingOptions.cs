using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A1 RID: 417
	[Guid("0002445B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IErrorCheckingOptions
	{
		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06001D6F RID: 7535
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06001D70 RID: 7536
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06001D71 RID: 7537
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06001D72 RID: 7538
		// (set) Token: 0x06001D73 RID: 7539
		[DispId(2201)]
		bool BackgroundChecking { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06001D74 RID: 7540
		// (set) Token: 0x06001D75 RID: 7541
		[DispId(2202)]
		XlColorIndex IndicatorColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06001D76 RID: 7542
		// (set) Token: 0x06001D77 RID: 7543
		[DispId(2203)]
		bool EvaluateToError { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06001D78 RID: 7544
		// (set) Token: 0x06001D79 RID: 7545
		[DispId(2204)]
		bool TextDate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06001D7A RID: 7546
		// (set) Token: 0x06001D7B RID: 7547
		[DispId(2205)]
		bool NumberAsText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06001D7C RID: 7548
		// (set) Token: 0x06001D7D RID: 7549
		[DispId(2206)]
		bool InconsistentFormula { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06001D7E RID: 7550
		// (set) Token: 0x06001D7F RID: 7551
		[DispId(2207)]
		bool OmittedCells { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06001D80 RID: 7552
		// (set) Token: 0x06001D81 RID: 7553
		[DispId(2208)]
		bool UnlockedFormulaCells { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06001D82 RID: 7554
		// (set) Token: 0x06001D83 RID: 7555
		[DispId(2209)]
		bool EmptyCellReferences { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06001D84 RID: 7556
		// (set) Token: 0x06001D85 RID: 7557
		[DispId(2296)]
		bool ListDataValidation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
