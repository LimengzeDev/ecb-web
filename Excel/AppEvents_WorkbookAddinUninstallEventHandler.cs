using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C1 RID: 705
	// (Invoke) Token: 0x06003B02 RID: 15106
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookAddinUninstallEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
