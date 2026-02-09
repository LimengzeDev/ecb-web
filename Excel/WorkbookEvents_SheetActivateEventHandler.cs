using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002FE RID: 766
	// (Invoke) Token: 0x06003E5E RID: 15966
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetActivateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
