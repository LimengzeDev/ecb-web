using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000196 RID: 406
	// (Invoke) Token: 0x06001579 RID: 5497
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_DocumentBeforeSaveEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);
}
