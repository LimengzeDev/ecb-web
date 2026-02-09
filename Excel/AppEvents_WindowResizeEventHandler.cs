using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C2 RID: 706
	// (Invoke) Token: 0x06003B04 RID: 15108
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WindowResizeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
