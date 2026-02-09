using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002D5 RID: 725
	// (Invoke) Token: 0x06003BFA RID: 15354
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ChartEvents_MouseUpEventHandler([In] int Button, [In] int Shift, [In] int x, [In] int y);
}
