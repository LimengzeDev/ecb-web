using System;

namespace System.IO.Compression
{
	// Token: 0x02000435 RID: 1077
	internal class OutputBuffer
	{
		// Token: 0x06002855 RID: 10325 RVA: 0x000B955E File Offset: 0x000B775E
		internal void UpdateBuffer(byte[] output)
		{
			this.byteBuffer = output;
			this.pos = 0;
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002856 RID: 10326 RVA: 0x000B956E File Offset: 0x000B776E
		internal int BytesWritten
		{
			get
			{
				return this.pos;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002857 RID: 10327 RVA: 0x000B9576 File Offset: 0x000B7776
		internal int FreeBytes
		{
			get
			{
				return this.byteBuffer.Length - this.pos;
			}
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000B9588 File Offset: 0x000B7788
		internal void WriteUInt16(ushort value)
		{
			byte[] array = this.byteBuffer;
			int num = this.pos;
			this.pos = num + 1;
			array[num] = (byte)value;
			byte[] array2 = this.byteBuffer;
			num = this.pos;
			this.pos = num + 1;
			array2[num] = (byte)(value >> 8);
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x000B95CC File Offset: 0x000B77CC
		internal void WriteBits(int n, uint bits)
		{
			this.bitBuf |= bits << this.bitCount;
			this.bitCount += n;
			if (this.bitCount >= 16)
			{
				byte[] array = this.byteBuffer;
				int num = this.pos;
				this.pos = num + 1;
				array[num] = (byte)this.bitBuf;
				byte[] array2 = this.byteBuffer;
				num = this.pos;
				this.pos = num + 1;
				array2[num] = (byte)(this.bitBuf >> 8);
				this.bitCount -= 16;
				this.bitBuf >>= 16;
			}
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x000B9668 File Offset: 0x000B7868
		internal void FlushBits()
		{
			while (this.bitCount >= 8)
			{
				byte[] array = this.byteBuffer;
				int num = this.pos;
				this.pos = num + 1;
				array[num] = (byte)this.bitBuf;
				this.bitCount -= 8;
				this.bitBuf >>= 8;
			}
			if (this.bitCount > 0)
			{
				byte[] array2 = this.byteBuffer;
				int num = this.pos;
				this.pos = num + 1;
				array2[num] = (byte)this.bitBuf;
				this.bitBuf = 0U;
				this.bitCount = 0;
			}
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x000B96F1 File Offset: 0x000B78F1
		internal void WriteBytes(byte[] byteArray, int offset, int count)
		{
			if (this.bitCount == 0)
			{
				Array.Copy(byteArray, offset, this.byteBuffer, this.pos, count);
				this.pos += count;
				return;
			}
			this.WriteBytesUnaligned(byteArray, offset, count);
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x000B9728 File Offset: 0x000B7928
		private void WriteBytesUnaligned(byte[] byteArray, int offset, int count)
		{
			for (int i = 0; i < count; i++)
			{
				byte b = byteArray[offset + i];
				this.WriteByteUnaligned(b);
			}
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x000B974E File Offset: 0x000B794E
		private void WriteByteUnaligned(byte b)
		{
			this.WriteBits(8, (uint)b);
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x000B9758 File Offset: 0x000B7958
		internal int BitsInBuffer
		{
			get
			{
				return this.bitCount / 8 + 1;
			}
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x000B9764 File Offset: 0x000B7964
		internal OutputBuffer.BufferState DumpState()
		{
			OutputBuffer.BufferState result;
			result.pos = this.pos;
			result.bitBuf = this.bitBuf;
			result.bitCount = this.bitCount;
			return result;
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x000B9799 File Offset: 0x000B7999
		internal void RestoreState(OutputBuffer.BufferState state)
		{
			this.pos = state.pos;
			this.bitBuf = state.bitBuf;
			this.bitCount = state.bitCount;
		}

		// Token: 0x04002214 RID: 8724
		private byte[] byteBuffer;

		// Token: 0x04002215 RID: 8725
		private int pos;

		// Token: 0x04002216 RID: 8726
		private uint bitBuf;

		// Token: 0x04002217 RID: 8727
		private int bitCount;

		// Token: 0x0200082B RID: 2091
		internal struct BufferState
		{
			// Token: 0x040035CA RID: 13770
			internal int pos;

			// Token: 0x040035CB RID: 13771
			internal uint bitBuf;

			// Token: 0x040035CC RID: 13772
			internal int bitCount;
		}
	}
}
