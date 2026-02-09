using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D1 RID: 465
	// (Invoke) Token: 0x0600179E RID: 6046
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_XMLAfterInsertEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] bool InUndoRedo);
}
