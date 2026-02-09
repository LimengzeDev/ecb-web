using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C0 RID: 448
	// (Invoke) Token: 0x06001603 RID: 5635
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_WindowSizeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
