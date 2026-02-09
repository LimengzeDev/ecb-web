using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002E7 RID: 743
	// (Invoke) Token: 0x06003CC8 RID: 15560
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_ChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
