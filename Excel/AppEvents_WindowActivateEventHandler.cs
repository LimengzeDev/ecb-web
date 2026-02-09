using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C3 RID: 707
	// (Invoke) Token: 0x06003B06 RID: 15110
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WindowActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
