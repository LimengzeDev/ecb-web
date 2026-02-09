using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000C3 RID: 195
	[DefaultMember("Type")]
	[Guid("000C0367-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface SearchScope : _IMsoDispObj
	{
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000734 RID: 1844
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000735 RID: 1845
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000736 RID: 1846
		[DispId(0)]
		[IndexerName("Type")]
		MsoSearchIn Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000737 RID: 1847
		[DispId(1)]
		ScopeFolder ScopeFolder { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
