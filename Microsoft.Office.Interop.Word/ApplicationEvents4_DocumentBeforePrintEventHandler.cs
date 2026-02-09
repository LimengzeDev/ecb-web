using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001AE RID: 430
	// (Invoke) Token: 0x060015DF RID: 5599
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_DocumentBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);
}
