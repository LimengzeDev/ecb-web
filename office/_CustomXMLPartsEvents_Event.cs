using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000133 RID: 307
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(_CustomXMLPartsEvents\u0000), typeof(_CustomXMLPartsEvents_EventProvider\u0000))]
	public interface _CustomXMLPartsEvents_Event
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000A80 RID: 2688
		// (remove) Token: 0x06000A81 RID: 2689
		event _CustomXMLPartsEvents_PartAfterAddEventHandler PartAfterAdd;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000A82 RID: 2690
		// (remove) Token: 0x06000A83 RID: 2691
		event _CustomXMLPartsEvents_PartBeforeDeleteEventHandler PartBeforeDelete;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000A84 RID: 2692
		// (remove) Token: 0x06000A85 RID: 2693
		event _CustomXMLPartsEvents_PartAfterLoadEventHandler PartAfterLoad;
	}
}
