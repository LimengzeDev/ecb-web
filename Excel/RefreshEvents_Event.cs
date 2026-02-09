using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002AB RID: 683
	[ComEventInterface(typeof(RefreshEvents\u0000), typeof(RefreshEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface RefreshEvents_Event
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060038F1 RID: 14577
		// (remove) Token: 0x060038F2 RID: 14578
		event RefreshEvents_BeforeRefreshEventHandler BeforeRefresh;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060038F3 RID: 14579
		// (remove) Token: 0x060038F4 RID: 14580
		event RefreshEvents_AfterRefreshEventHandler AfterRefresh;
	}
}
