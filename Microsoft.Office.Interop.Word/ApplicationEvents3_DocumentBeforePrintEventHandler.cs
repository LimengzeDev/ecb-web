using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000195 RID: 405
	// (Invoke) Token: 0x06001577 RID: 5495
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_DocumentBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
