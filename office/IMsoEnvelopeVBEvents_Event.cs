using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B5 RID: 181
	[ComEventInterface(typeof(IMsoEnvelopeVBEvents\u0000), typeof(IMsoEnvelopeVBEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface IMsoEnvelopeVBEvents_Event
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000713 RID: 1811
		// (remove) Token: 0x06000714 RID: 1812
		event IMsoEnvelopeVBEvents_EnvelopeShowEventHandler EnvelopeShow;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000715 RID: 1813
		// (remove) Token: 0x06000716 RID: 1814
		event IMsoEnvelopeVBEvents_EnvelopeHideEventHandler EnvelopeHide;
	}
}
