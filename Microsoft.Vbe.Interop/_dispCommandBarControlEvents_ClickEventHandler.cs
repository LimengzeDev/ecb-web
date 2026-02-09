using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200001F RID: 31
	// (Invoke) Token: 0x0600006B RID: 107
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void _dispCommandBarControlEvents_ClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object CommandBarControl, [In] ref bool handled, [In] ref bool CancelDefault);
}
