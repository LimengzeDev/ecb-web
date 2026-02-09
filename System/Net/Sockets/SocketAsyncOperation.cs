using System;

namespace System.Net.Sockets
{
	// Token: 0x02000379 RID: 889
	public enum SocketAsyncOperation
	{
		// Token: 0x04001E48 RID: 7752
		None,
		// Token: 0x04001E49 RID: 7753
		Accept,
		// Token: 0x04001E4A RID: 7754
		Connect,
		// Token: 0x04001E4B RID: 7755
		Disconnect,
		// Token: 0x04001E4C RID: 7756
		Receive,
		// Token: 0x04001E4D RID: 7757
		ReceiveFrom,
		// Token: 0x04001E4E RID: 7758
		ReceiveMessageFrom,
		// Token: 0x04001E4F RID: 7759
		Send,
		// Token: 0x04001E50 RID: 7760
		SendPackets,
		// Token: 0x04001E51 RID: 7761
		SendTo
	}
}
