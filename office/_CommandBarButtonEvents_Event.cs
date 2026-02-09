using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200009A RID: 154
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(_CommandBarButtonEvents\u0000), typeof(_CommandBarButtonEvents_EventProvider\u0000))]
	public interface _CommandBarButtonEvents_Event
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600067D RID: 1661
		// (remove) Token: 0x0600067E RID: 1662
		event _CommandBarButtonEvents_ClickEventHandler Click;
	}
}
