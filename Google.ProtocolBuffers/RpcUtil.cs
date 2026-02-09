using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000AE RID: 174
	public static class RpcUtil
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x0001C1E0 File Offset: 0x0001A3E0
		public static Action<T> SpecializeCallback<T>(Action<IMessage> action) where T : IMessage<T>
		{
			return delegate(T message)
			{
				action(message);
			};
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0001C26C File Offset: 0x0001A46C
		public static Action<IMessage> GeneralizeCallback<TMessage, TBuilder>(Action<TMessage> action, TMessage defaultInstance) where TMessage : class, IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
		{
			return delegate(IMessage message)
			{
				TMessage tmessage = message as TMessage;
				if (tmessage == null)
				{
					TBuilder tbuilder = defaultInstance.CreateBuilderForType();
					TBuilder tbuilder2 = tbuilder.MergeFrom(message);
					tmessage = tbuilder2.Build();
				}
				action(tmessage);
			};
		}
	}
}
