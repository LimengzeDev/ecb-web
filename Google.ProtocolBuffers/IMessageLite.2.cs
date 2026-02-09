using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200000B RID: 11
	public interface IMessageLite<TMessage> : IMessageLite
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A9 RID: 169
		TMessage DefaultInstanceForType { get; }
	}
}
