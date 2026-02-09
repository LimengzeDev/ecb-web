using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200000C RID: 12
	public interface IMessageLite<TMessage, TBuilder> : IMessageLite<TMessage>, IMessageLite where TMessage : IMessageLite<TMessage, TBuilder> where TBuilder : IBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x060000AA RID: 170
		TBuilder CreateBuilderForType();

		// Token: 0x060000AB RID: 171
		TBuilder ToBuilder();
	}
}
