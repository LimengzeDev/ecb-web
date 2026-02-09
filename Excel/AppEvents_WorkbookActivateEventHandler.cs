using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002BA RID: 698
	// (Invoke) Token: 0x06003AF4 RID: 15092
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
