using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002D4 RID: 724
	// (Invoke) Token: 0x06003BF8 RID: 15352
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ChartEvents_MouseDownEventHandler([In] int Button, [In] int Shift, [In] int x, [In] int y);
}
