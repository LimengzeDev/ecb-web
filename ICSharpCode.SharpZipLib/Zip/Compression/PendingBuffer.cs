using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	// Token: 0x02000042 RID: 66
	public class PendingBuffer
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00010064 File Offset: 0x0000F064
		public PendingBuffer() : this(4096)
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0001007C File Offset: 0x0000F07C
		public PendingBuffer(int bufferSize)
		{
			this.buffer_ = new byte[bufferSize];
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0001009C File Offset: 0x0000F09C
		public void Reset()
		{
			this.start = (this.end = (this.bitCount = 0));
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000100C4 File Offset: 0x0000F0C4
		public void WriteByte(int value)
		{
			this.buffer_[this.end++] = (byte)value;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000100EC File Offset: 0x0000F0EC
		public void WriteShort(int value)
		{
			this.buffer_[this.end++] = (byte)value;
			this.buffer_[this.end++] = (byte)(value >> 8);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00010130 File Offset: 0x0000F130
		public void WriteInt(int value)
		{
			this.buffer_[this.end++] = (byte)value;
			this.buffer_[this.end++] = (byte)(value >> 8);
			this.buffer_[this.end++] = (byte)(value >> 16);
			this.buffer_[this.end++] = (byte)(value >> 24);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000101B0 File Offset: 0x0000F1B0
		public void WriteBlock(byte[] block, int offset, int length)
		{
			Array.Copy(block, offset, this.buffer_, this.end, length);
			this.end += length;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x000101E0 File Offset: 0x0000F1E0
		public int BitCount
		{
			get
			{
				return this.bitCount;
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000101F4 File Offset: 0x0000F1F4
		public void AlignToByte()
		{
			if (this.bitCount > 0)
			{
				this.buffer_[this.end++] = (byte)this.bits;
				if (this.bitCount > 8)
				{
					this.buffer_[this.end++] = (byte)(this.bits >> 8);
				}
			}
			this.bits = 0U;
			this.bitCount = 0;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00010264 File Offset: 0x0000F264
		public void WriteBits(int b, int count)
		{
			this.bits |= (uint)((uint)b << this.bitCount);
			this.bitCount += count;
			if (this.bitCount >= 16)
			{
				this.buffer_[this.end++] = (byte)this.bits;
				this.buffer_[this.end++] = (byte)(this.bits >> 8);
				this.bits >>= 16;
				this.bitCount -= 16;
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00010300 File Offset: 0x0000F300
		public void WriteShortMSB(int s)
		{
			this.buffer_[this.end++] = (byte)(s >> 8);
			this.buffer_[this.end++] = (byte)s;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00010344 File Offset: 0x0000F344
		public bool IsFlushed
		{
			get
			{
				return this.end == 0;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0001035C File Offset: 0x0000F35C
		public int Flush(byte[] output, int offset, int length)
		{
			if (this.bitCount >= 8)
			{
				this.buffer_[this.end++] = (byte)this.bits;
				this.bits >>= 8;
				this.bitCount -= 8;
			}
			if (length > this.end - this.start)
			{
				length = this.end - this.start;
				Array.Copy(this.buffer_, this.start, output, offset, length);
				this.start = 0;
				this.end = 0;
			}
			else
			{
				Array.Copy(this.buffer_, this.start, output, offset, length);
				this.start += length;
			}
			return length;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00010414 File Offset: 0x0000F414
		public byte[] ToByteArray()
		{
			byte[] array = new byte[this.end - this.start];
			Array.Copy(this.buffer_, this.start, array, 0, array.Length);
			this.start = 0;
			this.end = 0;
			return array;
		}

		// Token: 0x040001AF RID: 431
		private byte[] buffer_;

		// Token: 0x040001B0 RID: 432
		private int start;

		// Token: 0x040001B1 RID: 433
		private int end;

		// Token: 0x040001B2 RID: 434
		private uint bits;

		// Token: 0x040001B3 RID: 435
		private int bitCount;
	}
}
