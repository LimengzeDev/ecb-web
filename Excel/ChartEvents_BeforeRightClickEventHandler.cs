using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002D7 RID: 727
	// (Invoke) Token: 0x06003BFE RID: 15358
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ChartEvents_BeforeRightClickEventHandler([In] [Out] ref bool Cancel);
}
