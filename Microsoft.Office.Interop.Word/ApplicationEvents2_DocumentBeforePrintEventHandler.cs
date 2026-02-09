using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000187 RID: 391
	// (Invoke) Token: 0x0600152D RID: 5421
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_DocumentBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
