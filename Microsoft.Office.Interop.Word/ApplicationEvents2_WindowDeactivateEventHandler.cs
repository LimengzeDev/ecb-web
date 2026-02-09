using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200018B RID: 395
	// (Invoke) Token: 0x06001535 RID: 5429
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
