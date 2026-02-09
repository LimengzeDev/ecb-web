using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002E2 RID: 738
	// (Invoke) Token: 0x06003CBE RID: 15550
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void DocEvents_BeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
