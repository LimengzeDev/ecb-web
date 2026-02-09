using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001CC RID: 460
	[ComEventInterface(typeof(DocumentEvents2\u0000), typeof(DocumentEvents2_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface DocumentEvents2_Event
	{
		// Token: 0x1400008F RID: 143
		// (add) Token: 0x06001789 RID: 6025
		// (remove) Token: 0x0600178A RID: 6026
		event DocumentEvents2_NewEventHandler New;

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x0600178B RID: 6027
		// (remove) Token: 0x0600178C RID: 6028
		event DocumentEvents2_OpenEventHandler Open;

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x0600178D RID: 6029
		// (remove) Token: 0x0600178E RID: 6030
		event DocumentEvents2_CloseEventHandler Close;

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x0600178F RID: 6031
		// (remove) Token: 0x06001790 RID: 6032
		event DocumentEvents2_SyncEventHandler Sync;

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x06001791 RID: 6033
		// (remove) Token: 0x06001792 RID: 6034
		event DocumentEvents2_XMLAfterInsertEventHandler XMLAfterInsert;

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x06001793 RID: 6035
		// (remove) Token: 0x06001794 RID: 6036
		event DocumentEvents2_XMLBeforeDeleteEventHandler XMLBeforeDelete;
	}
}
