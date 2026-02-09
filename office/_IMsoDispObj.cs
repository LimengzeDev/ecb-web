using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200004C RID: 76
	[Guid("000C0300-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _IMsoDispObj
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000016 RID: 22
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000017 RID: 23
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
