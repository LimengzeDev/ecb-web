using System;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000044 RID: 68
	public interface IDescriptorProto<TOptions>
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004AC RID: 1196
		string Name { get; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004AD RID: 1197
		TOptions Options { get; }
	}
}
