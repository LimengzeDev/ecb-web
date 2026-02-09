using System;

namespace System.Net.Mail
{
	// Token: 0x0200026F RID: 623
	[Flags]
	public enum DeliveryNotificationOptions
	{
		// Token: 0x040017BA RID: 6074
		None = 0,
		// Token: 0x040017BB RID: 6075
		OnSuccess = 1,
		// Token: 0x040017BC RID: 6076
		OnFailure = 2,
		// Token: 0x040017BD RID: 6077
		Delay = 4,
		// Token: 0x040017BE RID: 6078
		Never = 134217728
	}
}
