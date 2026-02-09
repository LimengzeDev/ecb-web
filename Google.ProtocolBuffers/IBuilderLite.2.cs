using System;
using System.IO;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000003 RID: 3
	public interface IBuilderLite<TMessage, TBuilder> : IBuilderLite where TMessage : IMessageLite<TMessage, TBuilder> where TBuilder : IBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x0600000C RID: 12
		TBuilder Clear();

		// Token: 0x0600000D RID: 13
		TBuilder MergeFrom(IMessageLite other);

		// Token: 0x0600000E RID: 14
		TMessage Build();

		// Token: 0x0600000F RID: 15
		TMessage BuildPartial();

		// Token: 0x06000010 RID: 16
		TBuilder Clone();

		// Token: 0x06000011 RID: 17
		TBuilder MergeFrom(ICodedInputStream input);

		// Token: 0x06000012 RID: 18
		TBuilder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry);

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19
		TMessage DefaultInstanceForType { get; }

		// Token: 0x06000014 RID: 20
		TBuilder MergeDelimitedFrom(Stream input);

		// Token: 0x06000015 RID: 21
		TBuilder MergeDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry);

		// Token: 0x06000016 RID: 22
		TBuilder MergeFrom(ByteString data);

		// Token: 0x06000017 RID: 23
		TBuilder MergeFrom(ByteString data, ExtensionRegistry extensionRegistry);

		// Token: 0x06000018 RID: 24
		TBuilder MergeFrom(byte[] data);

		// Token: 0x06000019 RID: 25
		TBuilder MergeFrom(byte[] data, ExtensionRegistry extensionRegistry);

		// Token: 0x0600001A RID: 26
		TBuilder MergeFrom(Stream input);

		// Token: 0x0600001B RID: 27
		TBuilder MergeFrom(Stream input, ExtensionRegistry extensionRegistry);
	}
}
