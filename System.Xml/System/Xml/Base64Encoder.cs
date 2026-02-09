using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000063 RID: 99
	internal abstract class Base64Encoder
	{
		// Token: 0x0600037D RID: 893 RVA: 0x0000DED9 File Offset: 0x0000C0D9
		internal Base64Encoder()
		{
			this.charsLine = new char[76];
		}

		// Token: 0x0600037E RID: 894
		internal abstract void WriteChars(char[] chars, int index, int count);

		// Token: 0x0600037F RID: 895 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
		internal void Encode(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > buffer.Length - index)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.leftOverBytesCount > 0)
			{
				int num = this.leftOverBytesCount;
				while (num < 3 && count > 0)
				{
					this.leftOverBytes[num++] = buffer[index++];
					count--;
				}
				if (count == 0 && num < 3)
				{
					this.leftOverBytesCount = num;
					return;
				}
				int count2 = Convert.ToBase64CharArray(this.leftOverBytes, 0, 3, this.charsLine, 0);
				this.WriteChars(this.charsLine, 0, count2);
			}
			this.leftOverBytesCount = count % 3;
			if (this.leftOverBytesCount > 0)
			{
				count -= this.leftOverBytesCount;
				if (this.leftOverBytes == null)
				{
					this.leftOverBytes = new byte[3];
				}
				for (int i = 0; i < this.leftOverBytesCount; i++)
				{
					this.leftOverBytes[i] = buffer[index + count + i];
				}
			}
			int num2 = index + count;
			int num3 = 57;
			while (index < num2)
			{
				if (index + num3 > num2)
				{
					num3 = num2 - index;
				}
				int count3 = Convert.ToBase64CharArray(buffer, index, num3, this.charsLine, 0);
				this.WriteChars(this.charsLine, 0, count3);
				index += num3;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000E034 File Offset: 0x0000C234
		internal void Flush()
		{
			if (this.leftOverBytesCount > 0)
			{
				int count = Convert.ToBase64CharArray(this.leftOverBytes, 0, this.leftOverBytesCount, this.charsLine, 0);
				this.WriteChars(this.charsLine, 0, count);
				this.leftOverBytesCount = 0;
			}
		}

		// Token: 0x06000381 RID: 897
		internal abstract Task WriteCharsAsync(char[] chars, int index, int count);

		// Token: 0x06000382 RID: 898 RVA: 0x0000E07C File Offset: 0x0000C27C
		internal async Task EncodeAsync(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > buffer.Length - index)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.leftOverBytesCount > 0)
			{
				int num = this.leftOverBytesCount;
				while (num < 3 && count > 0)
				{
					byte[] array = this.leftOverBytes;
					int num2 = num++;
					int num3 = index;
					index = num3 + 1;
					array[num2] = buffer[num3];
					num3 = count;
					count = num3 - 1;
				}
				if (count == 0 && num < 3)
				{
					this.leftOverBytesCount = num;
					return;
				}
				int count2 = Convert.ToBase64CharArray(this.leftOverBytes, 0, 3, this.charsLine, 0);
				await this.WriteCharsAsync(this.charsLine, 0, count2).ConfigureAwait(false);
			}
			this.leftOverBytesCount = count % 3;
			if (this.leftOverBytesCount > 0)
			{
				count -= this.leftOverBytesCount;
				if (this.leftOverBytes == null)
				{
					this.leftOverBytes = new byte[3];
				}
				for (int i = 0; i < this.leftOverBytesCount; i++)
				{
					this.leftOverBytes[i] = buffer[index + count + i];
				}
			}
			int endIndex = index + count;
			int chunkSize = 57;
			while (index < endIndex)
			{
				if (index + chunkSize > endIndex)
				{
					chunkSize = endIndex - index;
				}
				int count3 = Convert.ToBase64CharArray(buffer, index, chunkSize, this.charsLine, 0);
				await this.WriteCharsAsync(this.charsLine, 0, count3).ConfigureAwait(false);
				index += chunkSize;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000E0DC File Offset: 0x0000C2DC
		internal async Task FlushAsync()
		{
			if (this.leftOverBytesCount > 0)
			{
				int count = Convert.ToBase64CharArray(this.leftOverBytes, 0, this.leftOverBytesCount, this.charsLine, 0);
				await this.WriteCharsAsync(this.charsLine, 0, count).ConfigureAwait(false);
				this.leftOverBytesCount = 0;
			}
		}

		// Token: 0x0400019A RID: 410
		private byte[] leftOverBytes;

		// Token: 0x0400019B RID: 411
		private int leftOverBytesCount;

		// Token: 0x0400019C RID: 412
		private char[] charsLine;

		// Token: 0x0400019D RID: 413
		internal const int Base64LineSize = 76;

		// Token: 0x0400019E RID: 414
		internal const int LineSizeInBytes = 57;
	}
}
