using System;

namespace System.Net.WebSockets
{
	// Token: 0x0200023C RID: 572
	public enum WebSocketState
	{
		// Token: 0x040016BC RID: 5820
		None,
		// Token: 0x040016BD RID: 5821
		Connecting,
		// Token: 0x040016BE RID: 5822
		Open,
		// Token: 0x040016BF RID: 5823
		CloseSent,
		// Token: 0x040016C0 RID: 5824
		CloseReceived,
		// Token: 0x040016C1 RID: 5825
		Closed,
		// Token: 0x040016C2 RID: 5826
		Aborted
	}
}
