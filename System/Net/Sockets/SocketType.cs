using System;

namespace System.Net.Sockets
{
	// Token: 0x02000385 RID: 901
	public enum SocketType
	{
		// Token: 0x04001F1D RID: 7965
		Stream = 1,
		// Token: 0x04001F1E RID: 7966
		Dgram,
		// Token: 0x04001F1F RID: 7967
		Raw,
		// Token: 0x04001F20 RID: 7968
		Rdm,
		// Token: 0x04001F21 RID: 7969
		Seqpacket,
		// Token: 0x04001F22 RID: 7970
		Unknown = -1
	}
}
