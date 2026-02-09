using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000094 RID: 148
	[TypeLibType(16)]
	[ComEventInterface(typeof(_CommandBarComboBoxEvents\u0000), typeof(_CommandBarComboBoxEvents_EventProvider\u0000))]
	[ComVisible(false)]
	public interface _CommandBarComboBoxEvents_Event
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000615 RID: 1557
		// (remove) Token: 0x06000616 RID: 1558
		event _CommandBarComboBoxEvents_ChangeEventHandler Change;
	}
}
