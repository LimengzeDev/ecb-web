using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002FF RID: 767
	// (Invoke) Token: 0x06003E60 RID: 15968
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetDeactivateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
