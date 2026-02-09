using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D5 RID: 213
	[TypeLibType(4288)]
	[Guid("000C1533-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ODSOFilter : _IMsoDispObj
	{
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600079A RID: 1946
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600079B RID: 1947
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600079C RID: 1948
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600079D RID: 1949
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600079E RID: 1950
		// (set) Token: 0x0600079F RID: 1951
		[DispId(3)]
		string Column { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060007A0 RID: 1952
		// (set) Token: 0x060007A1 RID: 1953
		[DispId(4)]
		MsoFilterComparison Comparison { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060007A2 RID: 1954
		// (set) Token: 0x060007A3 RID: 1955
		[DispId(5)]
		string CompareTo { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060007A4 RID: 1956
		// (set) Token: 0x060007A5 RID: 1957
		[DispId(6)]
		MsoFilterConjunction Conjunction { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
