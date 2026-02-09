using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002F2 RID: 754
	// (Invoke) Token: 0x06003E46 RID: 15942
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_BeforeCloseEventHandler([In] [Out] ref bool Cancel);
}
