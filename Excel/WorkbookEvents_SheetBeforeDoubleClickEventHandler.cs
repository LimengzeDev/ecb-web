using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002FC RID: 764
	// (Invoke) Token: 0x06003E5A RID: 15962
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
