using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C4 RID: 708
	// (Invoke) Token: 0x06003B08 RID: 15112
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
