using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FE RID: 254
	[Guid("000C038C-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[DefaultMember("Passed")]
	[ComImport]
	public interface MsoDebugOptions_UTRunResult : _IMsoDispObj
	{
		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000926 RID: 2342
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000927 RID: 2343
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000928 RID: 2344
		[DispId(0)]
		[IndexerName("Passed")]
		bool Passed { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000929 RID: 2345
		[DispId(1)]
		string ErrorString { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
