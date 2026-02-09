using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200019E RID: 414
	[Guid("00024458-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotCell
	{
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06001D40 RID: 7488
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06001D41 RID: 7489
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06001D42 RID: 7490
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06001D43 RID: 7491
		[DispId(2189)]
		XlPivotCellType PivotCellType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06001D44 RID: 7492
		[DispId(716)]
		PivotTable PivotTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06001D45 RID: 7493
		[DispId(2091)]
		PivotField DataField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06001D46 RID: 7494
		[DispId(731)]
		PivotField PivotField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06001D47 RID: 7495
		[DispId(740)]
		PivotItem PivotItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06001D48 RID: 7496
		[DispId(2190)]
		PivotItemList RowItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06001D49 RID: 7497
		[DispId(2191)]
		PivotItemList ColumnItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06001D4A RID: 7498
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06001D4B RID: 7499
		[DispId(2295)]
		string Dummy18 { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06001D4C RID: 7500
		[DispId(2193)]
		XlConsolidationFunction CustomSubtotalFunction { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
