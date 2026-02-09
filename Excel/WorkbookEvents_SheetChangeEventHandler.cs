using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000301 RID: 769
	// (Invoke) Token: 0x06003E64 RID: 15972
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
