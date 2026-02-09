using System;

namespace System.Net
{
	// Token: 0x0200017F RID: 383
	[__DynamicallyInvokable]
	public enum WebExceptionStatus
	{
		// Token: 0x04001217 RID: 4631
		[__DynamicallyInvokable]
		Success,
		// Token: 0x04001218 RID: 4632
		NameResolutionFailure,
		// Token: 0x04001219 RID: 4633
		[__DynamicallyInvokable]
		ConnectFailure,
		// Token: 0x0400121A RID: 4634
		ReceiveFailure,
		// Token: 0x0400121B RID: 4635
		[__DynamicallyInvokable]
		SendFailure,
		// Token: 0x0400121C RID: 4636
		PipelineFailure,
		// Token: 0x0400121D RID: 4637
		[__DynamicallyInvokable]
		RequestCanceled,
		// Token: 0x0400121E RID: 4638
		ProtocolError,
		// Token: 0x0400121F RID: 4639
		ConnectionClosed,
		// Token: 0x04001220 RID: 4640
		TrustFailure,
		// Token: 0x04001221 RID: 4641
		SecureChannelFailure,
		// Token: 0x04001222 RID: 4642
		ServerProtocolViolation,
		// Token: 0x04001223 RID: 4643
		KeepAliveFailure,
		// Token: 0x04001224 RID: 4644
		[__DynamicallyInvokable]
		Pending,
		// Token: 0x04001225 RID: 4645
		Timeout,
		// Token: 0x04001226 RID: 4646
		ProxyNameResolutionFailure,
		// Token: 0x04001227 RID: 4647
		[__DynamicallyInvokable]
		UnknownError,
		// Token: 0x04001228 RID: 4648
		[__DynamicallyInvokable]
		MessageLengthLimitExceeded,
		// Token: 0x04001229 RID: 4649
		CacheEntryNotFound,
		// Token: 0x0400122A RID: 4650
		RequestProhibitedByCachePolicy,
		// Token: 0x0400122B RID: 4651
		RequestProhibitedByProxy
	}
}
