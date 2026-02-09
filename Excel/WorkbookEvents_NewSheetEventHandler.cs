using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002F5 RID: 757
	// (Invoke) Token: 0x06003E4C RID: 15948
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_NewSheetEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
