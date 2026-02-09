using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200018E RID: 398
	// (Invoke) Token: 0x0600153B RID: 5435
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_WindowBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
}
