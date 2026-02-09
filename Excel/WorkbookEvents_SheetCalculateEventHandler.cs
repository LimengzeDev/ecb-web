using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000300 RID: 768
	// (Invoke) Token: 0x06003E62 RID: 15970
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetCalculateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
