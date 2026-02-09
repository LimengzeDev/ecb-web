using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D0 RID: 208
	[TypeLibType(4288)]
	[Guid("000C1530-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OfficeDataSourceObject
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000782 RID: 1922
		// (set) Token: 0x06000783 RID: 1923
		[DispId(1)]
		string ConnectString { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000784 RID: 1924
		// (set) Token: 0x06000785 RID: 1925
		[DispId(2)]
		string Table { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000786 RID: 1926
		// (set) Token: 0x06000787 RID: 1927
		[DispId(3)]
		string DataSource { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000788 RID: 1928
		[DispId(4)]
		object Columns { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000789 RID: 1929
		[DispId(5)]
		int RowCount { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x0600078A RID: 1930
		[DispId(6)]
		object Filters { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600078B RID: 1931
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([In] MsoMoveRow MsoMoveRow, [In] int RowNbr = 1);

		// Token: 0x0600078C RID: 1932
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.BStr)] [In] string bstrSrc = "", [MarshalAs(UnmanagedType.BStr)] [In] string bstrConnect = "", [MarshalAs(UnmanagedType.BStr)] [In] string bstrTable = "", [In] int fOpenExclusive = 0, [In] int fNeverPrompt = 1);

		// Token: 0x0600078D RID: 1933
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSortOrder([MarshalAs(UnmanagedType.BStr)] [In] string SortField1, [In] bool SortAscending1 = true, [MarshalAs(UnmanagedType.BStr)] [In] string SortField2 = "", [In] bool SortAscending2 = true, [MarshalAs(UnmanagedType.BStr)] [In] string SortField3 = "", [In] bool SortAscending3 = true);

		// Token: 0x0600078E RID: 1934
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyFilter();
	}
}
