using System;
using System.IO;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000AB RID: 171
	public sealed class MessageStreamWriter<T> where T : IMessage<T>
	{
		// Token: 0x06000B9B RID: 2971 RVA: 0x0001BF03 File Offset: 0x0001A103
		public MessageStreamWriter(Stream output)
		{
			this.codedOutput = CodedOutputStream.CreateInstance(output);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0001BF17 File Offset: 0x0001A117
		public void Write(T message)
		{
			this.codedOutput.WriteMessage(1, "item", message);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0001BF30 File Offset: 0x0001A130
		public void Flush()
		{
			this.codedOutput.Flush();
		}

		// Token: 0x040002B1 RID: 689
		private readonly CodedOutputStream codedOutput;
	}
}
