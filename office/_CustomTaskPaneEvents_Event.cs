using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000166 RID: 358
	[TypeLibType(16)]
	[ComEventInterface(typeof(_CustomTaskPaneEvents\u0000), typeof(_CustomTaskPaneEvents_EventProvider\u0000))]
	[ComVisible(false)]
	public interface _CustomTaskPaneEvents_Event
	{
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000BBE RID: 3006
		// (remove) Token: 0x06000BBF RID: 3007
		event _CustomTaskPaneEvents_VisibleStateChangeEventHandler VisibleStateChange;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000BC0 RID: 3008
		// (remove) Token: 0x06000BC1 RID: 3009
		event _CustomTaskPaneEvents_DockPositionStateChangeEventHandler DockPositionStateChange;
	}
}
