using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002FA RID: 762
	// (Invoke) Token: 0x06003E56 RID: 15958
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
