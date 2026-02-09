using System;
using System.IO;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200000A RID: 10
	public interface IMessageLite
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600009B RID: 155
		bool IsInitialized { get; }

		// Token: 0x0600009C RID: 156
		void WriteTo(ICodedOutputStream output);

		// Token: 0x0600009D RID: 157
		void WriteDelimitedTo(Stream output);

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600009E RID: 158
		int SerializedSize { get; }

		// Token: 0x0600009F RID: 159
		bool Equals(object other);

		// Token: 0x060000A0 RID: 160
		int GetHashCode();

		// Token: 0x060000A1 RID: 161
		string ToString();

		// Token: 0x060000A2 RID: 162
		void PrintTo(TextWriter writer);

		// Token: 0x060000A3 RID: 163
		ByteString ToByteString();

		// Token: 0x060000A4 RID: 164
		byte[] ToByteArray();

		// Token: 0x060000A5 RID: 165
		void WriteTo(Stream output);

		// Token: 0x060000A6 RID: 166
		IBuilderLite WeakCreateBuilderForType();

		// Token: 0x060000A7 RID: 167
		IBuilderLite WeakToBuilder();

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A8 RID: 168
		IMessageLite WeakDefaultInstanceForType { get; }
	}
}
