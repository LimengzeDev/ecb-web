using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002FB RID: 763
	// (Invoke) Token: 0x06003E58 RID: 15960
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_SheetSelectionChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
