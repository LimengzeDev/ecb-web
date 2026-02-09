using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C8 RID: 456
	[TypeLibType(16)]
	[ComEventInterface(typeof(DocumentEvents\u0000), typeof(DocumentEvents_EventProvider\u0000))]
	[ComVisible(false)]
	public interface DocumentEvents_Event
	{
		// Token: 0x1400008C RID: 140
		// (add) Token: 0x0600177D RID: 6013
		// (remove) Token: 0x0600177E RID: 6014
		event DocumentEvents_NewEventHandler New;

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x0600177F RID: 6015
		// (remove) Token: 0x06001780 RID: 6016
		event DocumentEvents_OpenEventHandler Open;

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x06001781 RID: 6017
		// (remove) Token: 0x06001782 RID: 6018
		event DocumentEvents_CloseEventHandler Close;
	}
}
