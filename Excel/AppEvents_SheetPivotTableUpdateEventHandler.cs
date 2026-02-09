using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C6 RID: 710
	// (Invoke) Token: 0x06003B0C RID: 15116
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetPivotTableUpdateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
