using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B9 RID: 697
	// (Invoke) Token: 0x06003AF2 RID: 15090
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookOpenEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
