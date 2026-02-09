using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002DA RID: 730
	// (Invoke) Token: 0x06003C04 RID: 15364
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ChartEvents_BeforeDoubleClickEventHandler([In] int ElementID, [In] int Arg1, [In] int Arg2, [In] [Out] ref bool Cancel);
}
