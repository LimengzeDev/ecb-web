using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002F8 RID: 760
	// (Invoke) Token: 0x06003E52 RID: 15954
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_WindowResizeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
