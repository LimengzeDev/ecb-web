using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000305 RID: 773
	// (Invoke) Token: 0x06003E6C RID: 15980
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_PivotTableOpenConnectionEventHandler([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
