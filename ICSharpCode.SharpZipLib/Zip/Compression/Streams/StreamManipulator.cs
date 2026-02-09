using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression.Streams
{
	// Token: 0x0200003B RID: 59
	public class StreamManipulator
	{
		// Token: 0x0600025E RID: 606 RVA: 0x0000D82C File Offset: 0x0000C82C
		public int PeekBits(int bitCount)
		{
			if (this.bitsInBuffer_ < bitCount)
			{
				if (this.windowStart_ == this.windowEnd_)
				{
					return -1;
				}
				this.buffer_ |= (uint)((uint)((int)(this.window_[this.windowStart_++] & byte.MaxValue) | (int)(this.window_[this.windowStart_++] & byte.MaxValue) << 8) << this.bitsInBuffer_);
				this.bitsInBuffer_ += 16;
			}
			return (int)((ulong)this.buffer_ & (ulong)((long)((1 << bitCount) - 1)));
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000D8CC File Offset: 0x0000C8CC
		public void DropBits(int bitCount)
		{
			this.buffer_ >>= bitCount;
			this.bitsInBuffer_ -= bitCount;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000D8F8 File Offset: 0x0000C8F8
		public int GetBits(int bitCount)
		{
			int num = this.PeekBits(bitCount);
			if (num >= 0)
			{
				this.DropBits(bitCount);
			}
			return num;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000D91C File Offset: 0x0000C91C
		public int AvailableBits
		{
			get
			{
				return this.bitsInBuffer_;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000D930 File Offset: 0x0000C930
		public int AvailableBytes
		{
			get
			{
				return this.windowEnd_ - this.windowStart_ + (this.bitsInBuffer_ >> 3);
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000D954 File Offset: 0x0000C954
		public void SkipToByteBoundary()
		{
			this.buffer_ >>= (this.bitsInBuffer_ & 7);
			this.bitsInBuffer_ &= -8;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000D988 File Offset: 0x0000C988
		public bool IsNeedingInput
		{
			get
			{
				return this.windowStart_ == this.windowEnd_;
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000D9A4 File Offset: 0x0000C9A4
		public int CopyBytes(byte[] output, int offset, int length)
		{
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			if ((this.bitsInBuffer_ & 7) != 0)
			{
				throw new InvalidOperationException("Bit buffer is not byte aligned!");
			}
			int num = 0;
			while (this.bitsInBuffer_ > 0 && length > 0)
			{
				output[offset++] = (byte)this.buffer_;
				this.buffer_ >>= 8;
				this.bitsInBuffer_ -= 8;
				length--;
				num++;
			}
			if (length == 0)
			{
				return num;
			}
			int num2 = this.windowEnd_ - this.windowStart_;
			if (length > num2)
			{
				length = num2;
			}
			Array.Copy(this.window_, this.windowStart_, output, offset, length);
			this.windowStart_ += length;
			if ((this.windowStart_ - this.windowEnd_ & 1) != 0)
			{
				this.buffer_ = (uint)(this.window_[this.windowStart_++] & byte.MaxValue);
				this.bitsInBuffer_ = 8;
			}
			return num + length;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000DA98 File Offset: 0x0000CA98
		public void Reset()
		{
			this.buffer_ = 0U;
			this.windowStart_ = (this.windowEnd_ = (this.bitsInBuffer_ = 0));
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000DAC8 File Offset: 0x0000CAC8
		public void SetInput(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "Cannot be negative");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "Cannot be negative");
			}
			if (this.windowStart_ < this.windowEnd_)
			{
				throw new InvalidOperationException("Old input was not completely processed");
			}
			int num = offset + count;
			if (offset > num || num > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if ((count & 1) != 0)
			{
				this.buffer_ |= (uint)((uint)(buffer[offset++] & byte.MaxValue) << this.bitsInBuffer_);
				this.bitsInBuffer_ += 8;
			}
			this.window_ = buffer;
			this.windowStart_ = offset;
			this.windowEnd_ = num;
		}

		// Token: 0x04000140 RID: 320
		private byte[] window_;

		// Token: 0x04000141 RID: 321
		private int windowStart_;

		// Token: 0x04000142 RID: 322
		private int windowEnd_;

		// Token: 0x04000143 RID: 323
		private uint buffer_;

		// Token: 0x04000144 RID: 324
		private int bitsInBuffer_;
	}
}
