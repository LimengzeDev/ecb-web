using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002E9 RID: 745
	// (Invoke) Token: 0x06003CCC RID: 15564
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_PivotTableUpdateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
