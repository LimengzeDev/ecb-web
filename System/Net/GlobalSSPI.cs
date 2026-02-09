using System;

namespace System.Net
{
	// Token: 0x020001C4 RID: 452
	internal static class GlobalSSPI
	{
		// Token: 0x04001460 RID: 5216
		internal static SSPIInterface SSPIAuth = new SSPIAuthType();

		// Token: 0x04001461 RID: 5217
		internal static SSPIInterface SSPISecureChannel = new SSPISecureChannelType();
	}
}
