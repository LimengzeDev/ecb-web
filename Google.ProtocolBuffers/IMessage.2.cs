using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000010 RID: 16
	public interface IMessage<TMessage> : IMessage, IMessageLite<TMessage>, IMessageLite
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D4 RID: 212
		TMessage DefaultInstanceForType { get; }
	}
}
