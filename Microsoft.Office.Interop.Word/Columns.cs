using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000EC RID: 236
	[Guid("0002094B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Columns : IEnumerable
	{
		// Token: 0x0600077F RID: 1919
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000780 RID: 1920
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000781 RID: 1921
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000782 RID: 1922
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000783 RID: 1923
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000784 RID: 1924
		[DispId(100)]
		Column First { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000785 RID: 1925
		[DispId(101)]
		Column Last { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000786 RID: 1926
		// (set) Token: 0x06000787 RID: 1927
		[DispId(3)]
		float Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000788 RID: 1928
		// (set) Token: 0x06000789 RID: 1929
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600078A RID: 1930
		[DispId(103)]
		Shading Shading { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F1 RID: 1009
		[DispId(0)]
		Column this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600078C RID: 1932
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Column Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeColumn);

		// Token: 0x0600078D RID: 1933
		[DispId(199)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600078E RID: 1934
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600078F RID: 1935
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x06000790 RID: 1936
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFit();

		// Token: 0x06000791 RID: 1937
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeWidth();

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000792 RID: 1938
		[DispId(104)]
		int NestingLevel { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000793 RID: 1939
		// (set) Token: 0x06000794 RID: 1940
		[DispId(105)]
		float PreferredWidth { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000795 RID: 1941
		// (set) Token: 0x06000796 RID: 1942
		[DispId(106)]
		WdPreferredWidthType PreferredWidthType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
