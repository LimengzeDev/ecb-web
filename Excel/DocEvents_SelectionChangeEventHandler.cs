using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002E1 RID: 737
	// (Invoke) Token: 0x06003CBC RID: 15548
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_SelectionChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
