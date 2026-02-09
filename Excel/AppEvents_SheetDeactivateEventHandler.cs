using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B6 RID: 694
	// (Invoke) Token: 0x06003AEC RID: 15084
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_SheetDeactivateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
