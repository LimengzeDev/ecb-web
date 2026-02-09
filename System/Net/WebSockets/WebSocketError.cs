using System;

namespace System.Net.WebSockets
{
	// Token: 0x02000235 RID: 565
	public enum WebSocketError
	{
		// Token: 0x04001684 RID: 5764
		Success,
		// Token: 0x04001685 RID: 5765
		InvalidMessageType,
		// Token: 0x04001686 RID: 5766
		Faulted,
		// Token: 0x04001687 RID: 5767
		NativeError,
		// Token: 0x04001688 RID: 5768
		NotAWebSocket,
		// Token: 0x04001689 RID: 5769
		UnsupportedVersion,
		// Token: 0x0400168A RID: 5770
		UnsupportedProtocol,
		// Token: 0x0400168B RID: 5771
		HeaderError,
		// Token: 0x0400168C RID: 5772
		ConnectionClosedPrematurely,
		// Token: 0x0400168D RID: 5773
		InvalidState
	}
}
