using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000199 RID: 409
	// (Invoke) Token: 0x0600157F RID: 5503
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
