using System;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x0200000D RID: 13
	[ComVisible(false)]
	[ComEventInterface(typeof(FontEvents\u0000), typeof(FontEvents_EventProvider\u0000))]
	public interface FontEvents_Event
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000064 RID: 100
		// (remove) Token: 0x06000065 RID: 101
		event FontEvents_FontChangedEventHandler FontChanged;
	}
}
