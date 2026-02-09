using System;

namespace NPOI.Util.IO
{
	// Token: 0x020002B0 RID: 688
	public class LittleEndianByteArrayOutputStream : DelayableLittleEndianOutput, LittleEndianOutput
	{
		// Token: 0x06001926 RID: 6438 RVA: 0x000467C4 File Offset: 0x000449C4
		public LittleEndianByteArrayOutputStream(byte[] buf, int startOffset, int maxWriteLen)
		{
			if (startOffset < 0 || startOffset > buf.Length)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified startOffset (",
					startOffset,
					") is out of allowable range (0..",
					buf.Length,
					")"
				}));
			}
			this._buf = buf;
			this._writeIndex = startOffset;
			this._endIndex = startOffset + maxWriteLen;
			if (this._endIndex < startOffset || this._endIndex > buf.Length)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"calculated end index (",
					this._endIndex,
					") is out of allowable range (",
					this._writeIndex,
					"..",
					buf.Length,
					")"
				}));
			}
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x000468A5 File Offset: 0x00044AA5
		public LittleEndianByteArrayOutputStream(byte[] buf, int startOffset) : this(buf, startOffset, buf.Length - startOffset)
		{
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000468B4 File Offset: 0x00044AB4
		private void CheckPosition(int i)
		{
			if (i > this._endIndex - this._writeIndex)
			{
				throw new Exception(string.Format("Buffer overrun i={0};endIndex={1};writeIndex={2}", i, this._endIndex, this._writeIndex));
			}
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x000468F4 File Offset: 0x00044AF4
		public void WriteByte(int v)
		{
			this.CheckPosition(1);
			this._buf[this._writeIndex++] = (byte)v;
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x00046922 File Offset: 0x00044B22
		public void WriteDouble(double v)
		{
			this.WriteLong(BitConverter.DoubleToInt64Bits(v));
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x00046930 File Offset: 0x00044B30
		public void WriteInt(int v)
		{
			this.CheckPosition(4);
			int writeIndex = this._writeIndex;
			this._buf[writeIndex++] = (byte)(v & 255);
			this._buf[writeIndex++] = (byte)(v >> 8 & 255);
			this._buf[writeIndex++] = (byte)(v >> 16 & 255);
			this._buf[writeIndex++] = (byte)(v >> 24 & 255);
			this._writeIndex = writeIndex;
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x000469AA File Offset: 0x00044BAA
		public void WriteLong(long v)
		{
			this.WriteInt((int)v);
			this.WriteInt((int)(v >> 32));
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000469C0 File Offset: 0x00044BC0
		public void WriteShort(int v)
		{
			this.CheckPosition(2);
			int writeIndex = this._writeIndex;
			this._buf[writeIndex++] = (byte)(v & 255);
			this._buf[writeIndex++] = (byte)(v >> 8 & 255);
			this._writeIndex = writeIndex;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00046A0C File Offset: 0x00044C0C
		public void Write(byte[] b)
		{
			int num = b.Length;
			this.CheckPosition(num);
			Array.Copy(b, 0, this._buf, this._writeIndex, num);
			this._writeIndex += num;
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x00046A46 File Offset: 0x00044C46
		public void Write(byte[] b, int offset, int len)
		{
			this.CheckPosition(len);
			Array.Copy(b, offset, this._buf, this._writeIndex, len);
			this._writeIndex += len;
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x00046A71 File Offset: 0x00044C71
		public int WriteIndex
		{
			get
			{
				return this._writeIndex;
			}
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00046A7C File Offset: 0x00044C7C
		public LittleEndianOutput CreateDelayedOutput(int size)
		{
			this.CheckPosition(size);
			LittleEndianOutput result = new LittleEndianByteArrayOutputStream(this._buf, this._writeIndex, size);
			this._writeIndex += size;
			return result;
		}

		// Token: 0x04000BEE RID: 3054
		private byte[] _buf;

		// Token: 0x04000BEF RID: 3055
		private int _endIndex;

		// Token: 0x04000BF0 RID: 3056
		private int _writeIndex;
	}
}
