using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200012A RID: 298
	[ComVisible(false)]
	[ComEventInterface(typeof(_CustomXMLPartEvents\u0000), typeof(_CustomXMLPartEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface _CustomXMLPartEvents_Event
	{
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000A55 RID: 2645
		// (remove) Token: 0x06000A56 RID: 2646
		event _CustomXMLPartEvents_NodeAfterInsertEventHandler NodeAfterInsert;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000A57 RID: 2647
		// (remove) Token: 0x06000A58 RID: 2648
		event _CustomXMLPartEvents_NodeAfterDeleteEventHandler NodeAfterDelete;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000A59 RID: 2649
		// (remove) Token: 0x06000A5A RID: 2650
		event _CustomXMLPartEvents_NodeAfterReplaceEventHandler NodeAfterReplace;
	}
}
