using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C8 RID: 712
	// (Invoke) Token: 0x06003B10 RID: 15120
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookPivotTableOpenConnectionEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
