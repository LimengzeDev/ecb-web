using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200020D RID: 525
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00020896-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Scenarios
	{
		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x060029A0 RID: 10656
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x060029A1 RID: 10657
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x060029A2 RID: 10658
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060029A3 RID: 10659
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] object ChangingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Values, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Locked, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Hidden);

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x060029A4 RID: 10660
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060029A5 RID: 10661
		[DispId(913)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateSummary([In] XlSummaryReportType ReportType = XlSummaryReportType.xlStandardSummary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ResultCells);

		// Token: 0x060029A6 RID: 10662
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060029A7 RID: 10663
		[DispId(564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Merge([MarshalAs(UnmanagedType.Struct)] [In] object Source);

		// Token: 0x060029A8 RID: 10664
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
