using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C7 RID: 711
	// (Invoke) Token: 0x06003B0E RID: 15118
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookPivotTableCloseConnectionEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
