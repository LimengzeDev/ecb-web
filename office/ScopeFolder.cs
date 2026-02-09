using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000C2 RID: 194
	[TypeLibType(4160)]
	[DefaultMember("Name")]
	[Guid("000C0368-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ScopeFolder : _IMsoDispObj
	{
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600072E RID: 1838
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600072F RID: 1839
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000730 RID: 1840
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000731 RID: 1841
		[DispId(2)]
		string Path { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000732 RID: 1842
		[DispId(3)]
		ScopeFolders ScopeFolders { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000733 RID: 1843
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToSearchFolders();
	}
}
