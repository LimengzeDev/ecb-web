using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002E8 RID: 744
	// (Invoke) Token: 0x06003CCA RID: 15562
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_FollowHyperlinkEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);
}
