using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200018D RID: 397
	// (Invoke) Token: 0x06001539 RID: 5433
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_WindowBeforeRightClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
}
