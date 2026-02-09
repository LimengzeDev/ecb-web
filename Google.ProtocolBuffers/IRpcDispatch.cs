using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A8 RID: 168
	public interface IRpcDispatch
	{
		// Token: 0x06000B8A RID: 2954
		TMessage CallMethod<TMessage, TBuilder>(string method, IMessageLite request, IBuilderLite<TMessage, TBuilder> response) where TMessage : IMessageLite<TMessage, TBuilder> where TBuilder : IBuilderLite<TMessage, TBuilder>;
	}
}
