using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200012C RID: 300
	// (Invoke) Token: 0x06000A5E RID: 2654
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void _CustomXMLPartEvents_NodeAfterDeleteEventHandler([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldParentNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNextSibling, [In] bool InUndoRedo);
}
