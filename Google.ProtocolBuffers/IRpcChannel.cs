using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A5 RID: 165
	public interface IRpcChannel
	{
		// Token: 0x06000B81 RID: 2945
		void CallMethod(MethodDescriptor method, IRpcController controller, IMessage request, IMessage responsePrototype, Action<IMessage> done);
	}
}
