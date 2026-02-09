using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002E0 RID: 736
	[Flags]
	public enum NetworkInformationAccess
	{
		// Token: 0x04001A35 RID: 6709
		None = 0,
		// Token: 0x04001A36 RID: 6710
		Read = 1,
		// Token: 0x04001A37 RID: 6711
		Ping = 4
	}
}
