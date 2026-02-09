using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000007 RID: 7
	public interface IBuilder : IBuilderLite
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004A RID: 74
		bool IsInitialized { get; }

		// Token: 0x0600004B RID: 75
		IBuilder SetField(FieldDescriptor field, object value);

		// Token: 0x0600004C RID: 76
		IBuilder SetRepeatedField(FieldDescriptor field, int index, object value);

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004D RID: 77
		IDictionary<FieldDescriptor, object> AllFields { get; }

		// Token: 0x1700000F RID: 15
		object this[FieldDescriptor field]
		{
			get;
			set;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000050 RID: 80
		MessageDescriptor DescriptorForType { get; }

		// Token: 0x06000051 RID: 81
		int GetRepeatedFieldCount(FieldDescriptor field);

		// Token: 0x17000011 RID: 17
		object this[FieldDescriptor field, int index]
		{
			get;
			set;
		}

		// Token: 0x06000054 RID: 84
		bool HasField(FieldDescriptor field);

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000055 RID: 85
		// (set) Token: 0x06000056 RID: 86
		UnknownFieldSet UnknownFields { get; set; }

		// Token: 0x06000057 RID: 87
		IBuilder CreateBuilderForField(FieldDescriptor field);

		// Token: 0x06000058 RID: 88
		IBuilder WeakAddRepeatedField(FieldDescriptor field, object value);

		// Token: 0x06000059 RID: 89
		IBuilder WeakClear();

		// Token: 0x0600005A RID: 90
		IBuilder WeakClearField(FieldDescriptor field);

		// Token: 0x0600005B RID: 91
		IBuilder WeakMergeFrom(IMessage message);

		// Token: 0x0600005C RID: 92
		IBuilder WeakMergeFrom(ByteString data);

		// Token: 0x0600005D RID: 93
		IBuilder WeakMergeFrom(ByteString data, ExtensionRegistry registry);

		// Token: 0x0600005E RID: 94
		IBuilder WeakMergeFrom(ICodedInputStream input);

		// Token: 0x0600005F RID: 95
		IBuilder WeakMergeFrom(ICodedInputStream input, ExtensionRegistry registry);

		// Token: 0x06000060 RID: 96
		IMessage WeakBuild();

		// Token: 0x06000061 RID: 97
		IMessage WeakBuildPartial();

		// Token: 0x06000062 RID: 98
		IBuilder WeakClone();

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000063 RID: 99
		IMessage WeakDefaultInstanceForType { get; }
	}
}
