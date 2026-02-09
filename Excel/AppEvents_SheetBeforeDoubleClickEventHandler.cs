using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B3 RID: 691
	// (Invoke) Token: 0x06003AE6 RID: 15078
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_SheetBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
