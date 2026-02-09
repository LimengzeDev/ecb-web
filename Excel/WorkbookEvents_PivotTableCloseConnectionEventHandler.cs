using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000304 RID: 772
	// (Invoke) Token: 0x06003E6A RID: 15978
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_PivotTableCloseConnectionEventHandler([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
