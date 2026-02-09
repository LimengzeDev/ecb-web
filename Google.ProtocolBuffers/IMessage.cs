using System;
using System.Collections.Generic;
using System.IO;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200000F RID: 15
	public interface IMessage : IMessageLite
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000C0 RID: 192
		MessageDescriptor DescriptorForType { get; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C1 RID: 193
		IDictionary<FieldDescriptor, object> AllFields { get; }

		// Token: 0x060000C2 RID: 194
		bool HasField(FieldDescriptor field);

		// Token: 0x17000025 RID: 37
		object this[FieldDescriptor field]
		{
			get;
		}

		// Token: 0x060000C4 RID: 196
		int GetRepeatedFieldCount(FieldDescriptor field);

		// Token: 0x17000026 RID: 38
		object this[FieldDescriptor field, int index]
		{
			get;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000C6 RID: 198
		UnknownFieldSet UnknownFields { get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C7 RID: 199
		bool IsInitialized { get; }

		// Token: 0x060000C8 RID: 200
		void WriteTo(ICodedOutputStream output);

		// Token: 0x060000C9 RID: 201
		void WriteDelimitedTo(Stream output);

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000CA RID: 202
		int SerializedSize { get; }

		// Token: 0x060000CB RID: 203
		bool Equals(object other);

		// Token: 0x060000CC RID: 204
		int GetHashCode();

		// Token: 0x060000CD RID: 205
		string ToString();

		// Token: 0x060000CE RID: 206
		ByteString ToByteString();

		// Token: 0x060000CF RID: 207
		byte[] ToByteArray();

		// Token: 0x060000D0 RID: 208
		void WriteTo(Stream output);

		// Token: 0x060000D1 RID: 209
		IBuilder WeakCreateBuilderForType();

		// Token: 0x060000D2 RID: 210
		IBuilder WeakToBuilder();

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000D3 RID: 211
		IMessage WeakDefaultInstanceForType { get; }
	}
}
