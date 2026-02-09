using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000303 RID: 771
	// (Invoke) Token: 0x06003E68 RID: 15976
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetPivotTableUpdateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
