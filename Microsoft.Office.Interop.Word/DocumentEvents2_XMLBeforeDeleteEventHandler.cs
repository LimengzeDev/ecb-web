using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D2 RID: 466
	// (Invoke) Token: 0x060017A0 RID: 6048
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void DocumentEvents2_XMLBeforeDeleteEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range DeletedRange, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [In] bool InUndoRedo);
}
