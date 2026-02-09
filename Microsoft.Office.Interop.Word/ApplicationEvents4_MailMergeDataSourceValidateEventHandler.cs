using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001BD RID: 445
	// (Invoke) Token: 0x060015FD RID: 5629
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_MailMergeDataSourceValidateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);
}
