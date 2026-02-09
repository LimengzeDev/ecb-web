using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002BE RID: 702
	// (Invoke) Token: 0x06003AFC RID: 15100
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);
}
