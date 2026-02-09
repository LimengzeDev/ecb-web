using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200019B RID: 411
	[TypeLibType(4304)]
	[Guid("000C1714-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoCorners
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06000C63 RID: 3171
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06000C64 RID: 3172
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000C65 RID: 3173
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06000C66 RID: 3174
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06000C67 RID: 3175
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
