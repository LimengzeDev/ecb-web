using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000011 RID: 17
	public interface IMessage<TMessage, TBuilder> : IMessage<TMessage>, IMessage, IMessageLite<TMessage, TBuilder>, IMessageLite<TMessage>, IMessageLite where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x060000D5 RID: 213
		TBuilder CreateBuilderForType();

		// Token: 0x060000D6 RID: 214
		TBuilder ToBuilder();
	}
}
