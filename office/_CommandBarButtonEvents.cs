using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000098 RID: 152
	[InterfaceType(2)]
	[Guid("000C0351-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface _CommandBarButtonEvents
	{
		// Token: 0x0600061A RID: 1562
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Click([MarshalAs(UnmanagedType.Interface)] [In] CommandBarButton Ctrl, [In] [Out] ref bool CancelDefault);
	}
}
