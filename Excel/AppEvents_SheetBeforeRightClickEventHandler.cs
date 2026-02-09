using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B4 RID: 692
	// (Invoke) Token: 0x06003AE8 RID: 15080
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_SheetBeforeRightClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
