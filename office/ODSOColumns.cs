using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D2 RID: 210
	[Guid("000C1532-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ODSOColumns : _IMsoDispObj
	{
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000795 RID: 1941
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000796 RID: 1942
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000797 RID: 1943
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000798 RID: 1944
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000799 RID: 1945
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object varIndex);
	}
}
