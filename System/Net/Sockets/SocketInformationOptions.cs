using System;

namespace System.Net.Sockets
{
	// Token: 0x02000374 RID: 884
	[Flags]
	public enum SocketInformationOptions
	{
		// Token: 0x04001E12 RID: 7698
		NonBlocking = 1,
		// Token: 0x04001E13 RID: 7699
		Connected = 2,
		// Token: 0x04001E14 RID: 7700
		Listening = 4,
		// Token: 0x04001E15 RID: 7701
		UseOnlyOverlappedIO = 8
	}
}
