using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000194 RID: 404
	// (Invoke) Token: 0x06001575 RID: 5493
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_DocumentBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
