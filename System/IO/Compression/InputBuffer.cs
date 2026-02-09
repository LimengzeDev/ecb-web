using System;

namespace System.IO.Compression
{
	// Token: 0x02000433 RID: 1075
	internal class InputBuffer
	{
		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x000B91C8 File Offset: 0x000B73C8
		public int AvailableBits
		{
			get
			{
				return this.bitsInBuffer;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002841 RID: 10305 RVA: 0x000B91D0 File Offset: 0x000B73D0
		public int AvailableBytes
		{
			get
			{
				return this.end - this.start + this.bitsInBuffer / 8;
			}
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x000B91E8 File Offset: 0x000B73E8
		public bool EnsureBitsAvailable(int count)
		{
			if (this.bitsInBuffer < count)
			{
				if (this.NeedsInput())
				{
					return false;
				}
				uint num = this.bitBuffer;
				byte[] array = this.buffer;
				int num2 = this.start;
				this.start = num2 + 1;
				this.bitBuffer = (num | array[num2] << (this.bitsInBuffer & 31));
				this.bitsInBuffer += 8;
				if (this.bitsInBuffer < count)
				{
					if (this.NeedsInput())
					{
						return false;
					}
					uint num3 = this.bitBuffer;
					byte[] array2 = this.buffer;
					num2 = this.start;
					this.start = num2 + 1;
					this.bitBuffer = (num3 | array2[num2] << (this.bitsInBuffer & 31));
					this.bitsInBuffer += 8;
				}
			}
			return true;
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x000B929C File Offset: 0x000B749C
		public uint TryLoad16Bits()
		{
			if (this.bitsInBuffer < 8)
			{
				if (this.start < this.end)
				{
					uint num = this.bitBuffer;
					byte[] array = this.buffer;
					int num2 = this.start;
					this.start = num2 + 1;
					this.bitBuffer = (num | array[num2] << (this.bitsInBuffer & 31));
					this.bitsInBuffer += 8;
				}
				if (this.start < this.end)
				{
					uint num3 = this.bitBuffer;
					byte[] array2 = this.buffer;
					int num2 = this.start;
					this.start = num2 + 1;
					this.bitBuffer = (num3 | array2[num2] << (this.bitsInBuffer & 31));
					this.bitsInBuffer += 8;
				}
			}
			else if (this.bitsInBuffer < 16 && this.start < this.end)
			{
				uint num4 = this.bitBuffer;
				byte[] array3 = this.buffer;
				int num2 = this.start;
				this.start = num2 + 1;
				this.bitBuffer = (num4 | array3[num2] << (this.bitsInBuffer & 31));
				this.bitsInBuffer += 8;
			}
			return this.bitBuffer;
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x000B93AB File Offset: 0x000B75AB
		private uint GetBitMask(int count)
		{
			return (1U << count) - 1U;
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x000B93B8 File Offset: 0x000B75B8
		public int GetBits(int count)
		{
			if (!this.EnsureBitsAvailable(count))
			{
				return -1;
			}
			int result = (int)(this.bitBuffer & this.GetBitMask(count));
			this.bitBuffer >>= count;
			this.bitsInBuffer -= count;
			return result;
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x000B9400 File Offset: 0x000B7600
		public int CopyTo(byte[] output, int offset, int length)
		{
			int num = 0;
			while (this.bitsInBuffer > 0 && length > 0)
			{
				output[offset++] = (byte)this.bitBuffer;
				this.bitBuffer >>= 8;
				this.bitsInBuffer -= 8;
				length--;
				num++;
			}
			if (length == 0)
			{
				return num;
			}
			int num2 = this.end - this.start;
			if (length > num2)
			{
				length = num2;
			}
			Array.Copy(this.buffer, this.start, output, offset, length);
			this.start += length;
			return num + length;
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x000B9491 File Offset: 0x000B7691
		public bool NeedsInput()
		{
			return this.start == this.end;
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000B94A1 File Offset: 0x000B76A1
		public void SetInput(byte[] buffer, int offset, int length)
		{
			this.buffer = buffer;
			this.start = offset;
			this.end = offset + length;
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x000B94BA File Offset: 0x000B76BA
		public void SkipBits(int n)
		{
			this.bitBuffer >>= n;
			this.bitsInBuffer -= n;
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x000B94DB File Offset: 0x000B76DB
		public void SkipToByteBoundary()
		{
			this.bitBuffer >>= this.bitsInBuffer % 8;
			this.bitsInBuffer -= this.bitsInBuffer % 8;
		}

		// Token: 0x0400220B RID: 8715
		private byte[] buffer;

		// Token: 0x0400220C RID: 8716
		private int start;

		// Token: 0x0400220D RID: 8717
		private int end;

		// Token: 0x0400220E RID: 8718
		private uint bitBuffer;

		// Token: 0x0400220F RID: 8719
		private int bitsInBuffer;
	}
}
