using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200019C RID: 412
	// (Invoke) Token: 0x06001585 RID: 5509
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents3_WindowBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
}
