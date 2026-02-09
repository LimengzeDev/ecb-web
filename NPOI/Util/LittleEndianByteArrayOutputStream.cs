using System;
using System.Globalization;

namespace NPOI.Util
{
	// Token: 0x02000587 RID: 1415
	public class LittleEndianByteArrayOutputStream : IDelayableLittleEndianOutput, ILittleEndianOutput
	{
		// Token: 0x0600300F RID: 12303 RVA: 0x0009C880 File Offset: 0x0009AA80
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

		// Token: 0x06003010 RID: 12304 RVA: 0x0009C961 File Offset: 0x0009AB61
		public LittleEndianByteArrayOutputStream(byte[] buf, int startOffset) : this(buf, startOffset, buf.Length - startOffset)
		{
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x0009C970 File Offset: 0x0009AB70
		private void CheckPosition(int i)
		{
			if (i > this._endIndex - this._writeIndex)
			{
				throw new RuntimeException(string.Format(CultureInfo.InvariantCulture, "Buffer overrun i={0};endIndex={1};writeIndex={2}", new object[]
				{
					i,
					this._endIndex,
					this._writeIndex
				}));
			}
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x0009C9D0 File Offset: 0x0009ABD0
		public void WriteByte(int v)
		{
			this.CheckPosition(1);
			this._buf[this._writeIndex++] = (byte)v;
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x0009C9FE File Offset: 0x0009ABFE
		public void WriteDouble(double v)
		{
			this.WriteLong(BitConverter.DoubleToInt64Bits(v));
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x0009CA0C File Offset: 0x0009AC0C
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

		// Token: 0x06003015 RID: 12309 RVA: 0x0009CA86 File Offset: 0x0009AC86
		public void WriteLong(long v)
		{
			this.WriteInt((int)v);
			this.WriteInt((int)(v >> 32));
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x0009CA9C File Offset: 0x0009AC9C
		public void WriteShort(int v)
		{
			this.CheckPosition(2);
			int writeIndex = this._writeIndex;
			this._buf[writeIndex++] = (byte)(v & 255);
			this._buf[writeIndex++] = (byte)(v >> 8 & 255);
			this._writeIndex = writeIndex;
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x0009CAE8 File Offset: 0x0009ACE8
		public void Write(byte[] b)
		{
			int num = b.Length;
			this.CheckPosition(num);
			Array.Copy(b, 0, this._buf, this._writeIndex, num);
			this._writeIndex += num;
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x0009CB22 File Offset: 0x0009AD22
		public void Write(byte[] b, int offset, int len)
		{
			this.CheckPosition(len);
			Array.Copy(b, offset, this._buf, this._writeIndex, len);
			this._writeIndex += len;
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06003019 RID: 12313 RVA: 0x0009CB4D File Offset: 0x0009AD4D
		public int WriteIndex
		{
			get
			{
				return this._writeIndex;
			}
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x0009CB58 File Offset: 0x0009AD58
		public ILittleEndianOutput CreateDelayedOutput(int size)
		{
			this.CheckPosition(size);
			ILittleEndianOutput result = new LittleEndianByteArrayOutputStream(this._buf, this._writeIndex, size);
			this._writeIndex += size;
			return result;
		}

		// Token: 0x040017E8 RID: 6120
		private byte[] _buf;

		// Token: 0x040017E9 RID: 6121
		private int _endIndex;

		// Token: 0x040017EA RID: 6122
		private int _writeIndex;
	}
}
