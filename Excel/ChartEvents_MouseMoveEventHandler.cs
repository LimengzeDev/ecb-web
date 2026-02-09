using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002D6 RID: 726
	// (Invoke) Token: 0x06003BFC RID: 15356
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ChartEvents_MouseMoveEventHandler([In] int Button, [In] int Shift, [In] int x, [In] int y);
}
