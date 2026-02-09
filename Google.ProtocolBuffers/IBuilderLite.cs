using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000002 RID: 2
	public interface IBuilderLite
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		bool IsInitialized { get; }

		// Token: 0x06000002 RID: 2
		IBuilderLite WeakClear();

		// Token: 0x06000003 RID: 3
		IBuilderLite WeakMergeFrom(IMessageLite message);

		// Token: 0x06000004 RID: 4
		IBuilderLite WeakMergeFrom(ByteString data);

		// Token: 0x06000005 RID: 5
		IBuilderLite WeakMergeFrom(ByteString data, ExtensionRegistry registry);

		// Token: 0x06000006 RID: 6
		IBuilderLite WeakMergeFrom(ICodedInputStream input);

		// Token: 0x06000007 RID: 7
		IBuilderLite WeakMergeFrom(ICodedInputStream input, ExtensionRegistry registry);

		// Token: 0x06000008 RID: 8
		IMessageLite WeakBuild();

		// Token: 0x06000009 RID: 9
		IMessageLite WeakBuildPartial();

		// Token: 0x0600000A RID: 10
		IBuilderLite WeakClone();

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11
		IMessageLite WeakDefaultInstanceForType { get; }
	}
}
