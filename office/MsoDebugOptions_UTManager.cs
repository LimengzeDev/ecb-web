using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000101 RID: 257
	[DefaultMember("UnitTests")]
	[TypeLibType(4176)]
	[Guid("000C0389-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MsoDebugOptions_UTManager : _IMsoDispObj
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000937 RID: 2359
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000938 RID: 2360
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000939 RID: 2361
		[DispId(0)]
		[IndexerName("UnitTests")]
		MsoDebugOptions_UTs UnitTests { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600093A RID: 2362
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NotifyStartOfTestSuiteRun();

		// Token: 0x0600093B RID: 2363
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NotifyEndOfTestSuiteRun();

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600093C RID: 2364
		// (set) Token: 0x0600093D RID: 2365
		[DispId(3)]
		bool ReportErrors { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
