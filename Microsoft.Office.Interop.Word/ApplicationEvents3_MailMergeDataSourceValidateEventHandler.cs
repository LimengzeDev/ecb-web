using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001A4 RID: 420
	// (Invoke) Token: 0x06001595 RID: 5525
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents3_MailMergeDataSourceValidateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);
}
