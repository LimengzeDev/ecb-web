using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001A6 RID: 422
	// (Invoke) Token: 0x06001599 RID: 5529
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents3_MailMergeWizardStateChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);
}
