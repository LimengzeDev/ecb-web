using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002F3 RID: 755
	// (Invoke) Token: 0x06003E48 RID: 15944
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_BeforeSaveEventHandler([In] bool SaveAsUI, [In] [Out] ref bool Cancel);
}
