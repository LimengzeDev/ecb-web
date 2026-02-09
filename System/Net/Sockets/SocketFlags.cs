using System;

namespace System.Net.Sockets
{
	// Token: 0x0200037E RID: 894
	[Flags]
	public enum SocketFlags
	{
		// Token: 0x04001ED3 RID: 7891
		None = 0,
		// Token: 0x04001ED4 RID: 7892
		OutOfBand = 1,
		// Token: 0x04001ED5 RID: 7893
		Peek = 2,
		// Token: 0x04001ED6 RID: 7894
		DontRoute = 4,
		// Token: 0x04001ED7 RID: 7895
		MaxIOVectorLength = 16,
		// Token: 0x04001ED8 RID: 7896
		Truncated = 256,
		// Token: 0x04001ED9 RID: 7897
		ControlDataTruncated = 512,
		// Token: 0x04001EDA RID: 7898
		Broadcast = 1024,
		// Token: 0x04001EDB RID: 7899
		Multicast = 2048,
		// Token: 0x04001EDC RID: 7900
		Partial = 32768
	}
}
