using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B1 RID: 689
	// (Invoke) Token: 0x06003AE2 RID: 15074
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_NewWorkbookEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
