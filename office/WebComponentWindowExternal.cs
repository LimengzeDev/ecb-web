using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DB RID: 219
	[TypeLibType(4304)]
	[Guid("000CD101-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebComponentWindowExternal
	{
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060007BF RID: 1983
		[DispId(1)]
		int InterfaceVersion { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060007C0 RID: 1984
		[DispId(2)]
		string ApplicationName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060007C1 RID: 1985
		[DispId(3)]
		int ApplicationVersion { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060007C2 RID: 1986
		[DispId(4)]
		object Application { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060007C3 RID: 1987
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CloseWindow();

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060007C4 RID: 1988
		[DispId(6)]
		WebComponent WebComponent { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
