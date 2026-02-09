using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001AD RID: 429
	[Guid("00024467-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IProtection
	{
		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06001DF2 RID: 7666
		[DispId(2032)]
		bool AllowFormattingCells { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06001DF3 RID: 7667
		[DispId(2033)]
		bool AllowFormattingColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06001DF4 RID: 7668
		[DispId(2034)]
		bool AllowFormattingRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06001DF5 RID: 7669
		[DispId(2035)]
		bool AllowInsertingColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06001DF6 RID: 7670
		[DispId(2036)]
		bool AllowInsertingRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06001DF7 RID: 7671
		[DispId(2037)]
		bool AllowInsertingHyperlinks { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06001DF8 RID: 7672
		[DispId(2038)]
		bool AllowDeletingColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06001DF9 RID: 7673
		[DispId(2039)]
		bool AllowDeletingRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06001DFA RID: 7674
		[DispId(2040)]
		bool AllowSorting { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06001DFB RID: 7675
		[DispId(2041)]
		bool AllowFiltering { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06001DFC RID: 7676
		[DispId(2042)]
		bool AllowUsingPivotTables { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06001DFD RID: 7677
		[DispId(2236)]
		AllowEditRanges AllowEditRanges { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
