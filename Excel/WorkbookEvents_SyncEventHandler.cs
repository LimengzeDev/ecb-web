using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000306 RID: 774
	// (Invoke) Token: 0x06003E6E RID: 15982
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SyncEventHandler([In] MsoSyncEventType SyncEventType);
}
