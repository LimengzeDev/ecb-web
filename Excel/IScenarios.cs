using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000124 RID: 292
	[Guid("00020896-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IScenarios : IEnumerable
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000F8D RID: 3981
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000F8E RID: 3982
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06000F8F RID: 3983
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000F90 RID: 3984
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] object ChangingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Values, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Locked, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Hidden);

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000F91 RID: 3985
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F92 RID: 3986
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateSummary([In] XlSummaryReportType ReportType = XlSummaryReportType.xlStandardSummary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ResultCells);

		// Token: 0x06000F93 RID: 3987
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000F94 RID: 3988
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Merge([MarshalAs(UnmanagedType.Struct)] [In] object Source);

		// Token: 0x06000F95 RID: 3989
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
