using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B7 RID: 695
	// (Invoke) Token: 0x06003AEE RID: 15086
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetCalculateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
