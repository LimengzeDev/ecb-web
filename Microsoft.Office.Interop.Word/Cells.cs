using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000ED RID: 237
	[Guid("0002094A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Cells : IEnumerable
	{
		// Token: 0x06000797 RID: 1943
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000798 RID: 1944
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000799 RID: 1945
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600079A RID: 1946
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x0600079B RID: 1947
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600079C RID: 1948
		// (set) Token: 0x0600079D RID: 1949
		[DispId(6)]
		float Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600079E RID: 1950
		// (set) Token: 0x0600079F RID: 1951
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x060007A0 RID: 1952
		// (set) Token: 0x060007A1 RID: 1953
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x060007A2 RID: 1954
		// (set) Token: 0x060007A3 RID: 1955
		[DispId(1104)]
		WdCellVerticalAlignment VerticalAlignment { [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060007A4 RID: 1956
		// (set) Token: 0x060007A5 RID: 1957
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060007A6 RID: 1958
		[DispId(101)]
		Shading Shading { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FF RID: 1023
		[DispId(0)]
		Cell this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060007A8 RID: 1960
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Cell Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeCell);

		// Token: 0x060007A9 RID: 1961
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x060007AA RID: 1962
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x060007AB RID: 1963
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([MarshalAs(UnmanagedType.Struct)] [In] ref object RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x060007AC RID: 1964
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge();

		// Token: 0x060007AD RID: 1965
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MergeBeforeSplit);

		// Token: 0x060007AE RID: 1966
		[DispId(206)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeHeight();

		// Token: 0x060007AF RID: 1967
		[DispId(207)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeWidth();

		// Token: 0x060007B0 RID: 1968
		[DispId(208)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFit();

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060007B1 RID: 1969
		[DispId(102)]
		int NestingLevel { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060007B2 RID: 1970
		// (set) Token: 0x060007B3 RID: 1971
		[DispId(103)]
		float PreferredWidth { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060007B4 RID: 1972
		// (set) Token: 0x060007B5 RID: 1973
		[DispId(104)]
		WdPreferredWidthType PreferredWidthType { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
