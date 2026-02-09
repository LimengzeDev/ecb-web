using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002BC RID: 700
	// (Invoke) Token: 0x06003AF8 RID: 15096
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);
}
