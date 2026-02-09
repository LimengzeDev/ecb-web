using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020002C9 RID: 713
	// (Invoke) Token: 0x06003B12 RID: 15122
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookSyncEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] MsoSyncEventType SyncEventType);
}
