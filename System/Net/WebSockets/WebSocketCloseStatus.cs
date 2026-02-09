using System;

namespace System.Net.WebSockets
{
	// Token: 0x02000232 RID: 562
	public enum WebSocketCloseStatus
	{
		// Token: 0x0400166F RID: 5743
		NormalClosure = 1000,
		// Token: 0x04001670 RID: 5744
		EndpointUnavailable,
		// Token: 0x04001671 RID: 5745
		ProtocolError,
		// Token: 0x04001672 RID: 5746
		InvalidMessageType,
		// Token: 0x04001673 RID: 5747
		Empty = 1005,
		// Token: 0x04001674 RID: 5748
		InvalidPayloadData = 1007,
		// Token: 0x04001675 RID: 5749
		PolicyViolation,
		// Token: 0x04001676 RID: 5750
		MessageTooBig,
		// Token: 0x04001677 RID: 5751
		MandatoryExtension,
		// Token: 0x04001678 RID: 5752
		InternalServerError
	}
}
