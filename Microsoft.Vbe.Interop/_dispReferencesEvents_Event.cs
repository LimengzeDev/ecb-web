using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000017 RID: 23
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(_dispReferencesEvents\u0000), typeof(_dispReferencesEvents_EventProvider\u0000))]
	public interface _dispReferencesEvents_Event
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600005C RID: 92
		// (remove) Token: 0x0600005D RID: 93
		event _dispReferencesEvents_ItemAddedEventHandler ItemAdded;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600005E RID: 94
		// (remove) Token: 0x0600005F RID: 95
		event _dispReferencesEvents_ItemRemovedEventHandler ItemRemoved;
	}
}
