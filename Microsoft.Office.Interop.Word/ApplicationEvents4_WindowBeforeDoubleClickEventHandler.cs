using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B5 RID: 437
	// (Invoke) Token: 0x060015ED RID: 5613
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_WindowBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);
}
