using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A7 RID: 167
	public interface IRpcServerStub : IDisposable
	{
		// Token: 0x06000B89 RID: 2953
		IMessageLite CallMethod(string methodName, ICodedInputStream input, ExtensionRegistry registry);
	}
}
