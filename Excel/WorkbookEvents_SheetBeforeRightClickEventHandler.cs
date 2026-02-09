using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002FD RID: 765
	// (Invoke) Token: 0x06003E5C RID: 15964
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetBeforeRightClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
