using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008E RID: 142
	[ComVisible(false)]
	[TypeLibType(16)]
	[ComEventInterface(typeof(_CommandBarsEvents\u0000), typeof(_CommandBarsEvents_EventProvider\u0000))]
	public interface _CommandBarsEvents_Event
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060005AD RID: 1453
		// (remove) Token: 0x060005AE RID: 1454
		event _CommandBarsEvents_OnUpdateEventHandler OnUpdate;
	}
}
