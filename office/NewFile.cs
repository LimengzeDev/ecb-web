using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D9 RID: 217
	[TypeLibType(4288)]
	[Guid("000C0936-0000-0000-C000-000000000046")]
	[ComImport]
	public interface NewFile : _IMsoDispObj
	{
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060007AD RID: 1965
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060007AE RID: 1966
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007AF RID: 1967
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Section, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Action);

		// Token: 0x060007B0 RID: 1968
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Remove([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Section, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Action);
	}
}
