using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B2 RID: 690
	// (Invoke) Token: 0x06003AE4 RID: 15076
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_SheetSelectionChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
