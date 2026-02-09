using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000306 RID: 774
	[__DynamicallyInvokable]
	public enum TcpState
	{
		// Token: 0x04001AD6 RID: 6870
		[__DynamicallyInvokable]
		Unknown,
		// Token: 0x04001AD7 RID: 6871
		[__DynamicallyInvokable]
		Closed,
		// Token: 0x04001AD8 RID: 6872
		[__DynamicallyInvokable]
		Listen,
		// Token: 0x04001AD9 RID: 6873
		[__DynamicallyInvokable]
		SynSent,
		// Token: 0x04001ADA RID: 6874
		[__DynamicallyInvokable]
		SynReceived,
		// Token: 0x04001ADB RID: 6875
		[__DynamicallyInvokable]
		Established,
		// Token: 0x04001ADC RID: 6876
		[__DynamicallyInvokable]
		FinWait1,
		// Token: 0x04001ADD RID: 6877
		[__DynamicallyInvokable]
		FinWait2,
		// Token: 0x04001ADE RID: 6878
		[__DynamicallyInvokable]
		CloseWait,
		// Token: 0x04001ADF RID: 6879
		[__DynamicallyInvokable]
		Closing,
		// Token: 0x04001AE0 RID: 6880
		[__DynamicallyInvokable]
		LastAck,
		// Token: 0x04001AE1 RID: 6881
		[__DynamicallyInvokable]
		TimeWait,
		// Token: 0x04001AE2 RID: 6882
		[__DynamicallyInvokable]
		DeleteTcb
	}
}
