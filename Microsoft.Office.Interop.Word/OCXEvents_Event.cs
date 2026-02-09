using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001DA RID: 474
	[ComVisible(false)]
	[ComEventInterface(typeof(OCXEvents\u0000), typeof(OCXEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface OCXEvents_Event
	{
		// Token: 0x14000097 RID: 151
		// (add) Token: 0x06001863 RID: 6243
		// (remove) Token: 0x06001864 RID: 6244
		event OCXEvents_GotFocusEventHandler GotFocus;

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x06001865 RID: 6245
		// (remove) Token: 0x06001866 RID: 6246
		event OCXEvents_LostFocusEventHandler LostFocus;
	}
}
