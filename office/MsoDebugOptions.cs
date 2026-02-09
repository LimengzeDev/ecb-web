using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A7 RID: 167
	[TypeLibType(4304)]
	[Guid("000C035A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MsoDebugOptions : _IMsoDispObj
	{
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060006A8 RID: 1704
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060006A9 RID: 1705
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060006AA RID: 1706
		// (set) Token: 0x060006AB RID: 1707
		[DispId(4)]
		int FeatureReports { [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060006AC RID: 1708
		// (set) Token: 0x060006AD RID: 1709
		[DispId(5)]
		bool OutputToDebugger { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060006AE RID: 1710
		// (set) Token: 0x060006AF RID: 1711
		[DispId(6)]
		bool OutputToFile { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060006B0 RID: 1712
		// (set) Token: 0x060006B1 RID: 1713
		[DispId(7)]
		bool OutputToMessageBox { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060006B2 RID: 1714
		[DispId(8)]
		object UnitTestManager { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IUnknown)] get; }

		// Token: 0x060006B3 RID: 1715
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddIgnoredAssertTag([MarshalAs(UnmanagedType.BStr)] [In] string bstrTagToIgnore);

		// Token: 0x060006B4 RID: 1716
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveIgnoredAssertTag([MarshalAs(UnmanagedType.BStr)] [In] string bstrTagToIgnore);
	}
}
