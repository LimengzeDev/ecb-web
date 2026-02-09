using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002BD RID: 701
	// (Invoke) Token: 0x06003AFA RID: 15098
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookBeforeSaveEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] bool SaveAsUI, [In] [Out] ref bool Cancel);
}
