using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E3 RID: 227
	[Guid("000C0377-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartDocument : _IMsoDispObj
	{
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600086C RID: 2156
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600086D RID: 2157
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600086E RID: 2158
		// (set) Token: 0x0600086F RID: 2159
		[DispId(1)]
		string SolutionID { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000870 RID: 2160
		// (set) Token: 0x06000871 RID: 2161
		[DispId(2)]
		string SolutionURL { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000872 RID: 2162
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickSolution([In] bool ConsiderAllSchemas = false);

		// Token: 0x06000873 RID: 2163
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshPane();
	}
}
