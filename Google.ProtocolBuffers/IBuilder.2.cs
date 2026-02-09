using System;
using System.IO;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000008 RID: 8
	public interface IBuilder<TMessage, TBuilder> : IBuilder, IBuilderLite<TMessage, TBuilder>, IBuilderLite where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x06000064 RID: 100
		TBuilder SetUnknownFields(UnknownFieldSet unknownFields);

		// Token: 0x06000065 RID: 101
		TBuilder Clear();

		// Token: 0x06000066 RID: 102
		TBuilder MergeFrom(IMessage other);

		// Token: 0x06000067 RID: 103
		TMessage Build();

		// Token: 0x06000068 RID: 104
		TMessage BuildPartial();

		// Token: 0x06000069 RID: 105
		TBuilder Clone();

		// Token: 0x0600006A RID: 106
		TBuilder MergeFrom(ICodedInputStream input);

		// Token: 0x0600006B RID: 107
		TBuilder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry);

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600006C RID: 108
		TMessage DefaultInstanceForType { get; }

		// Token: 0x0600006D RID: 109
		TBuilder ClearField(FieldDescriptor field);

		// Token: 0x0600006E RID: 110
		TBuilder AddRepeatedField(FieldDescriptor field, object value);

		// Token: 0x0600006F RID: 111
		TBuilder MergeUnknownFields(UnknownFieldSet unknownFields);

		// Token: 0x06000070 RID: 112
		TBuilder MergeDelimitedFrom(Stream input);

		// Token: 0x06000071 RID: 113
		TBuilder MergeDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry);

		// Token: 0x06000072 RID: 114
		TBuilder MergeFrom(ByteString data);

		// Token: 0x06000073 RID: 115
		TBuilder MergeFrom(ByteString data, ExtensionRegistry extensionRegistry);

		// Token: 0x06000074 RID: 116
		TBuilder MergeFrom(byte[] data);

		// Token: 0x06000075 RID: 117
		TBuilder MergeFrom(byte[] data, ExtensionRegistry extensionRegistry);

		// Token: 0x06000076 RID: 118
		TBuilder MergeFrom(Stream input);

		// Token: 0x06000077 RID: 119
		TBuilder MergeFrom(Stream input, ExtensionRegistry extensionRegistry);
	}
}
