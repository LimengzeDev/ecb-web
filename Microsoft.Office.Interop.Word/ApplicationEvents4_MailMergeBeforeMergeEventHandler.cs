using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001BA RID: 442
	// (Invoke) Token: 0x060015F7 RID: 5623
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_MailMergeBeforeMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] [Out] ref bool Cancel);
}
