using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C1 RID: 449
	// (Invoke) Token: 0x06001605 RID: 5637
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_XMLSelectionChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] ref int Reason);
}
