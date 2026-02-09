using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001A7 RID: 423
	// (Invoke) Token: 0x0600159B RID: 5531
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_WindowSizeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
