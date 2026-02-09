using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000188 RID: 392
	// (Invoke) Token: 0x0600152F RID: 5423
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_DocumentBeforeSaveEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);
}
