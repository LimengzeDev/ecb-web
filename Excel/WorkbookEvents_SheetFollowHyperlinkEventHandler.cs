using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000302 RID: 770
	// (Invoke) Token: 0x06003E66 RID: 15974
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetFollowHyperlinkEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);
}
