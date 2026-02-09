using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002E6 RID: 742
	[__DynamicallyInvokable]
	public enum OperationalStatus
	{
		// Token: 0x04001A46 RID: 6726
		[__DynamicallyInvokable]
		Up = 1,
		// Token: 0x04001A47 RID: 6727
		[__DynamicallyInvokable]
		Down,
		// Token: 0x04001A48 RID: 6728
		[__DynamicallyInvokable]
		Testing,
		// Token: 0x04001A49 RID: 6729
		[__DynamicallyInvokable]
		Unknown,
		// Token: 0x04001A4A RID: 6730
		[__DynamicallyInvokable]
		Dormant,
		// Token: 0x04001A4B RID: 6731
		[__DynamicallyInvokable]
		NotPresent,
		// Token: 0x04001A4C RID: 6732
		[__DynamicallyInvokable]
		LowerLayerDown
	}
}
