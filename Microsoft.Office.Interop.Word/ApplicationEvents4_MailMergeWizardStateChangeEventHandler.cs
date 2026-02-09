using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001BF RID: 447
	// (Invoke) Token: 0x06001601 RID: 5633
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_MailMergeWizardStateChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);
}
