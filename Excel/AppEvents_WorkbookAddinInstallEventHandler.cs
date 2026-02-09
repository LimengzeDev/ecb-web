using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C0 RID: 704
	// (Invoke) Token: 0x06003B00 RID: 15104
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookAddinInstallEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
