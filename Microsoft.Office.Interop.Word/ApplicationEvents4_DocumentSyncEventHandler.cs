using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C3 RID: 451
	// (Invoke) Token: 0x06001609 RID: 5641
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_DocumentSyncEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] MsoSyncEventType SyncEventType);
}
