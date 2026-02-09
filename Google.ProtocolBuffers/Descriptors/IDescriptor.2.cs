using System;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000076 RID: 118
	public interface IDescriptor<TProto> : IDescriptor where TProto : IMessage
	{
		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A1F RID: 2591
		TProto Proto { get; }
	}
}
