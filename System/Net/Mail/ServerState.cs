using System;

namespace System.Net.Mail
{
	// Token: 0x0200025D RID: 605
	internal enum ServerState
	{
		// Token: 0x0400175E RID: 5982
		Starting = 1,
		// Token: 0x0400175F RID: 5983
		Started,
		// Token: 0x04001760 RID: 5984
		Stopping,
		// Token: 0x04001761 RID: 5985
		Stopped,
		// Token: 0x04001762 RID: 5986
		Pausing,
		// Token: 0x04001763 RID: 5987
		Paused,
		// Token: 0x04001764 RID: 5988
		Continuing
	}
}
