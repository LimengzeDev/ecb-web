using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000198 RID: 408
	// (Invoke) Token: 0x0600157D RID: 5501
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_WindowActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
