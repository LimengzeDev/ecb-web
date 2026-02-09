using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B5 RID: 693
	// (Invoke) Token: 0x06003AEA RID: 15082
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_SheetActivateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
