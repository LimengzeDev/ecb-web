using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200019B RID: 411
	// (Invoke) Token: 0x06001583 RID: 5507
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_WindowBeforeRightClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
}
