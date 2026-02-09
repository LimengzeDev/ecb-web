using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B8 RID: 696
	// (Invoke) Token: 0x06003AF0 RID: 15088
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
