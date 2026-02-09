using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001AF RID: 431
	// (Invoke) Token: 0x060015E1 RID: 5601
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_DocumentBeforeSaveEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] [Out] ref bool Cancel);
}
