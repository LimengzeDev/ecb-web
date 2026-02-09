using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200016D RID: 365
	[TypeLibType(4160)]
	[Guid("000C0395-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IRibbonControl
	{
		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06000BCE RID: 3022
		[DispId(1)]
		string Id { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06000BCF RID: 3023
		[DispId(2)]
		object Context { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06000BD0 RID: 3024
		[DispId(3)]
		string Tag { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
