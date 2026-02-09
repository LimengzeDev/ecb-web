using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000281 RID: 641
	[InterfaceType(2)]
	[Guid("00024458-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface PivotCell
	{
		// Token: 0x17001B5E RID: 7006
		// (get) Token: 0x060036CD RID: 14029
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B5F RID: 7007
		// (get) Token: 0x060036CE RID: 14030
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B60 RID: 7008
		// (get) Token: 0x060036CF RID: 14031
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B61 RID: 7009
		// (get) Token: 0x060036D0 RID: 14032
		[DispId(2189)]
		XlPivotCellType PivotCellType { [DispId(2189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B62 RID: 7010
		// (get) Token: 0x060036D1 RID: 14033
		[DispId(716)]
		PivotTable PivotTable { [DispId(716)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B63 RID: 7011
		// (get) Token: 0x060036D2 RID: 14034
		[DispId(2091)]
		PivotField DataField { [DispId(2091)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B64 RID: 7012
		// (get) Token: 0x060036D3 RID: 14035
		[DispId(731)]
		PivotField PivotField { [DispId(731)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B65 RID: 7013
		// (get) Token: 0x060036D4 RID: 14036
		[DispId(740)]
		PivotItem PivotItem { [DispId(740)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x060036D5 RID: 14037
		[DispId(2190)]
		PivotItemList RowItems { [DispId(2190)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x060036D6 RID: 14038
		[DispId(2191)]
		PivotItemList ColumnItems { [DispId(2191)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x060036D7 RID: 14039
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B69 RID: 7017
		// (get) Token: 0x060036D8 RID: 14040
		[DispId(2295)]
		string Dummy18 { [DispId(2295)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B6A RID: 7018
		// (get) Token: 0x060036D9 RID: 14041
		[DispId(2193)]
		XlConsolidationFunction CustomSubtotalFunction { [DispId(2193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
