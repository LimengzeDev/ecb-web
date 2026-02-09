using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001AD RID: 429
	// (Invoke) Token: 0x060015DD RID: 5597
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_DocumentBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);
}
