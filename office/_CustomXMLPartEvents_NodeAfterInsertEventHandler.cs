using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200012B RID: 299
	// (Invoke) Token: 0x06000A5C RID: 2652
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void _CustomXMLPartEvents_NodeAfterInsertEventHandler([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NewNode, [In] bool InUndoRedo);
}
