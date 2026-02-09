using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002F4 RID: 756
	// (Invoke) Token: 0x06003E4A RID: 15946
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_BeforePrintEventHandler([In] [Out] ref bool Cancel);
}
