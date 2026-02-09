using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200019F RID: 415
	// (Invoke) Token: 0x0600158B RID: 5515
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents3_MailMergeAfterMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);
}
