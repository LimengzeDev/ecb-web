using System;

namespace System.Net
{
	// Token: 0x02000196 RID: 406
	internal class BufferOffsetSize
	{
		// Token: 0x06000FAC RID: 4012 RVA: 0x00051FD8 File Offset: 0x000501D8
		internal BufferOffsetSize(byte[] buffer, int offset, int size, bool copyBuffer)
		{
			if (copyBuffer)
			{
				byte[] array = new byte[size];
				System.Buffer.BlockCopy(buffer, offset, array, 0, size);
				offset = 0;
				buffer = array;
			}
			this.Buffer = buffer;
			this.Offset = offset;
			this.Size = size;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0005201B File Offset: 0x0005021B
		internal BufferOffsetSize(byte[] buffer, bool copyBuffer) : this(buffer, 0, buffer.Length, copyBuffer)
		{
		}

		// Token: 0x040012C8 RID: 4808
		internal byte[] Buffer;

		// Token: 0x040012C9 RID: 4809
		internal int Offset;

		// Token: 0x040012CA RID: 4810
		internal int Size;
	}
}
