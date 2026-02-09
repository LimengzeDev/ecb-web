using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B2 RID: 434
	// (Invoke) Token: 0x060015E7 RID: 5607
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
