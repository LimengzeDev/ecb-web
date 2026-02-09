using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002BB RID: 699
	// (Invoke) Token: 0x06003AF6 RID: 15094
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
