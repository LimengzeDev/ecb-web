using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002C5 RID: 709
	// (Invoke) Token: 0x06003B0A RID: 15114
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetFollowHyperlinkEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);
}
