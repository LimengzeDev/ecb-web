using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000057 RID: 87
	[ComVisible(false)]
	[TypeLibType(16)]
	[ComEventInterface(typeof(_dispReferences_Events\u0000), typeof(_dispReferences_Events_EventProvider\u0000))]
	public interface _dispReferences_Events_Event
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060001D2 RID: 466
		// (remove) Token: 0x060001D3 RID: 467
		event _dispReferences_Events_ItemAddedEventHandler ItemAdded;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060001D4 RID: 468
		// (remove) Token: 0x060001D5 RID: 469
		event _dispReferences_Events_ItemRemovedEventHandler ItemRemoved;
	}
}
