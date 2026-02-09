using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200012D RID: 301
	// (Invoke) Token: 0x06000A60 RID: 2656
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void _CustomXMLPartEvents_NodeAfterReplaceEventHandler([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NewNode, [In] bool InUndoRedo);
}
