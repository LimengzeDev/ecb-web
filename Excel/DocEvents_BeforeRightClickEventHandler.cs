using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002E3 RID: 739
	// (Invoke) Token: 0x06003CC0 RID: 15552
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void DocEvents_BeforeRightClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
