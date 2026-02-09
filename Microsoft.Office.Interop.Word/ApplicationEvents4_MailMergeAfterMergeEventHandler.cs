using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B8 RID: 440
	// (Invoke) Token: 0x060015F3 RID: 5619
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_MailMergeAfterMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);
}
