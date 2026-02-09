using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A9 RID: 169
	public interface IService
	{
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000B8B RID: 2955
		ServiceDescriptor DescriptorForType { get; }

		// Token: 0x06000B8C RID: 2956
		void CallMethod(MethodDescriptor method, IRpcController controller, IMessage request, Action<IMessage> done);

		// Token: 0x06000B8D RID: 2957
		IMessage GetRequestPrototype(MethodDescriptor method);

		// Token: 0x06000B8E RID: 2958
		IMessage GetResponsePrototype(MethodDescriptor method);
	}
}
