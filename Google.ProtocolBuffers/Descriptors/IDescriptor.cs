using System;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000075 RID: 117
	public interface IDescriptor
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A1B RID: 2587
		string Name { get; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A1C RID: 2588
		string FullName { get; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A1D RID: 2589
		FileDescriptor File { get; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A1E RID: 2590
		IMessage Proto { get; }
	}
}
