using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002BF RID: 703
	// (Invoke) Token: 0x06003AFE RID: 15102
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookNewSheetEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
