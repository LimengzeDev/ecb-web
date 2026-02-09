using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002F9 RID: 761
	// (Invoke) Token: 0x06003E54 RID: 15956
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_WindowActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
