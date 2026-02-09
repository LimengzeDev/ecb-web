using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002E0 RID: 736
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(DocEvents\u0000), typeof(DocEvents_EventProvider\u0000))]
	public interface DocEvents_Event
	{
		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06003CA9 RID: 15529
		// (remove) Token: 0x06003CAA RID: 15530
		event DocEvents_SelectionChangeEventHandler SelectionChange;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06003CAB RID: 15531
		// (remove) Token: 0x06003CAC RID: 15532
		event DocEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06003CAD RID: 15533
		// (remove) Token: 0x06003CAE RID: 15534
		event DocEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06003CAF RID: 15535
		// (remove) Token: 0x06003CB0 RID: 15536
		event DocEvents_ActivateEventHandler Activate;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x06003CB1 RID: 15537
		// (remove) Token: 0x06003CB2 RID: 15538
		event DocEvents_DeactivateEventHandler Deactivate;

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06003CB3 RID: 15539
		// (remove) Token: 0x06003CB4 RID: 15540
		event DocEvents_CalculateEventHandler Calculate;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06003CB5 RID: 15541
		// (remove) Token: 0x06003CB6 RID: 15542
		event DocEvents_ChangeEventHandler Change;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06003CB7 RID: 15543
		// (remove) Token: 0x06003CB8 RID: 15544
		event DocEvents_FollowHyperlinkEventHandler FollowHyperlink;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06003CB9 RID: 15545
		// (remove) Token: 0x06003CBA RID: 15546
		event DocEvents_PivotTableUpdateEventHandler PivotTableUpdate;
	}
}
