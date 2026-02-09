using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D6 RID: 214
	[Guid("000C1534-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ODSOFilters : _IMsoDispObj
	{
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060007A6 RID: 1958
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060007A7 RID: 1959
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060007A8 RID: 1960
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060007A9 RID: 1961
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060007AA RID: 1962
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([In] int Index);

		// Token: 0x060007AB RID: 1963
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string Column, [In] MsoFilterComparison Comparison, [In] MsoFilterConjunction Conjunction, [MarshalAs(UnmanagedType.BStr)] [In] string bstrCompareTo = "", [In] bool DeferUpdate = false);

		// Token: 0x060007AC RID: 1964
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index, [In] bool DeferUpdate = false);
	}
}
