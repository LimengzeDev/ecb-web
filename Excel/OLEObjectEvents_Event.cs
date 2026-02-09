using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200030D RID: 781
	[TypeLibType(16)]
	[ComEventInterface(typeof(OLEObjectEvents\u0000), typeof(OLEObjectEvents_EventProvider\u0000))]
	[ComVisible(false)]
	public interface OLEObjectEvents_Event
	{
		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x06003EB8 RID: 16056
		// (remove) Token: 0x06003EB9 RID: 16057
		event OLEObjectEvents_GotFocusEventHandler GotFocus;

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x06003EBA RID: 16058
		// (remove) Token: 0x06003EBB RID: 16059
		event OLEObjectEvents_LostFocusEventHandler LostFocus;
	}
}
